using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Functions.Auth
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly AppDbContext _db;

        public UserService(
            IUserRepository userRepository,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IEmailService emailService,
            AppDbContext db)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _emailService = emailService;
            _db = db;
        }

        public async Task<IEnumerable<UserResponseData>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseData>>(users);
        }

        public async Task<UserResponseData?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : _mapper.Map<UserResponseData>(user);
        }

        public async Task<AuthResponseData> RegisterAsync(UserRegisterData data)
        {
            var role = data.Role?.Trim();
            if (string.IsNullOrEmpty(role) ||
                role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Registration is only allowed for Candidate or Employer roles");
            }

            var existing = await _userRepository.GetByUsernameAsync(data.Username);
            if (existing != null)
                throw new InvalidOperationException("User already exists");

            var user = _mapper.Map<User>(data);
            user.Password = _passwordHasher.Hash(data.Password);

            var created = await _userRepository.CreateAsync(user);
            var token = _tokenService.GenerateToken(created.Id, created.Username, created.Role.ToString());

            // Fire-and-forget welcome email; failures are swallowed inside EmailService.
            _ = _emailService.SendEmailAsync(
                created.Email,
                "Welcome to TechMoldova!",
                $"<h2>Hi, {created.Username}!</h2>" +
                "<p>Thanks for joining TechMoldova - the heart of the local IT ecosystem.</p>" +
                "<p>Browse jobs, solve coding challenges, and connect with companies.</p>" +
                "<p>— The TechMoldova team</p>");

            return new AuthResponseData
            {
                Token = token,
                User = _mapper.Map<UserResponseData>(created)
            };
        }

        public async Task<AuthResponseData?> LoginAsync(UserLoginData data)
        {
            // Allow login by username or email.
            var user = await _userRepository.GetByUsernameAsync(data.Username);
            if (user == null && data.Username.Contains('@'))
            {
                user = await _userRepository.GetByEmailAsync(data.Username);
            }

            if (user == null || !_passwordHasher.Verify(data.Password, user.Password))
                return null;

            var token = _tokenService.GenerateToken(user.Id, user.Username, user.Role.ToString());

            return new AuthResponseData
            {
                Token = token,
                User = _mapper.Map<UserResponseData>(user)
            };
        }

        public async Task<UserResponseData?> UpdateAsync(int id, UserUpdateData data)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            if (data.Email != null) user.Email = data.Email;
            if (data.Profile != null)
            {
                if (data.Profile.Title != null) user.Title = data.Profile.Title;
                if (data.Profile.Location != null) user.Location = data.Profile.Location;
                if (data.Profile.Avatar != null) user.Avatar = data.Profile.Avatar;
                if (data.Profile.CodingScore != null) user.CodingScore = data.Profile.CodingScore;
                if (data.Profile.SolvedTasks != null) user.SolvedTasks = data.Profile.SolvedTasks;
                if (data.Profile.Rank != null) user.Rank = data.Profile.Rank;
            }

            var updated = await _userRepository.UpdateAsync(user);
            return _mapper.Map<UserResponseData>(updated);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            if (!_passwordHasher.Verify(currentPassword, user.Password))
                return false;

            user.Password = _passwordHasher.Hash(newPassword);
            await _userRepository.UpdateAsync(user);

            _ = _emailService.SendEmailAsync(
                user.Email,
                "Your TechMoldova password was changed",
                $"<h2>Hi, {user.Username}!</h2>" +
                "<p>Your password was just changed. If this was you, no action is needed.</p>" +
                "<p>If you didn't make this change, please reset your password immediately or contact support.</p>" +
                "<p>— The TechMoldova team</p>");

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            var email = user.Email;
            var username = user.Username;

            await _userRepository.DeleteAsync(id);

            // Notify the user their account has been deleted.
            _ = _emailService.SendEmailAsync(
                email,
                "Your TechMoldova account has been deleted",
                $"<h2>Hi, {username}.</h2>" +
                "<p>Your TechMoldova account has been permanently deleted as requested.</p>" +
                "<p>All your data has been removed from our system. If you didn't request this, " +
                "please contact us immediately.</p>" +
                "<p>We're sorry to see you go. You're always welcome back.</p>" +
                "<p>— The TechMoldova team</p>");

            return true;
        }

        // ─── Password reset ──────────────────────────────────────

        /// <summary>
        /// Issues a single-use reset token and emails it as a link to <paramref name="frontendBaseUrl"/>/reset-password?token=...
        /// Always succeeds silently (no enumeration of registered emails).
        /// </summary>
        public async System.Threading.Tasks.Task RequestPasswordResetAsync(string email, string frontendBaseUrl)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                // Don't leak whether the email is registered. Pretend everything went fine.
                return;
            }

            // Invalidate any previous unused tokens for this user.
            var stale = _db.PasswordResetTokens
                .Where(t => t.UserId == user.Id && t.UsedAt == null);
            _db.PasswordResetTokens.RemoveRange(stale);

            var rawToken = GenerateRawToken();
            var entity = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = HashToken(rawToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
            };
            _db.PasswordResetTokens.Add(entity);
            await _db.SaveChangesAsync();

            var resetUrl = $"{frontendBaseUrl.TrimEnd('/')}/reset-password?token={Uri.EscapeDataString(rawToken)}";
            await _emailService.SendEmailAsync(
                user.Email,
                "Reset your TechMoldova password",
                $"<h2>Hi, {user.Username}!</h2>" +
                "<p>We received a request to reset your TechMoldova password. " +
                $"Click the link below within the next hour to set a new one:</p>" +
                $"<p><a href=\"{resetUrl}\" style=\"display:inline-block;padding:12px 20px;background:#4d8eff;color:#fff;border-radius:6px;text-decoration:none;font-weight:bold\">Reset password</a></p>" +
                $"<p>Or paste this URL into your browser: <br/><code>{resetUrl}</code></p>" +
                "<p>If you didn't request this, just ignore the email — your password stays the same.</p>" +
                "<p>— The TechMoldova team</p>");
        }

        public async Task<bool> ResetPasswordAsync(string rawToken, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(rawToken)) return false;

            var hash = HashToken(rawToken);
            var token = await _db.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == hash);

            if (token == null) return false;
            if (token.UsedAt != null) return false;
            if (token.ExpiresAt < DateTime.UtcNow) return false;

            // Reject if the new password is the same as the current one.
            if (_passwordHasher.Verify(newPassword, token.User.Password))
                throw new InvalidOperationException("New password cannot be the same as your current password.");

            token.User.Password = _passwordHasher.Hash(newPassword);
            token.UsedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            _ = _emailService.SendEmailAsync(
                token.User.Email,
                "Your TechMoldova password was changed",
                $"<h2>Hi, {token.User.Username}!</h2>" +
                "<p>Your password was just reset via a password reset link. If this was you, no action is needed.</p>" +
                "<p>If you didn't make this change, please contact support immediately.</p>" +
                "<p>— The TechMoldova team</p>");

            return true;
        }

        private static string GenerateRawToken()
        {
            // 32 bytes = 256 bits → URL-safe base64 (~43 chars).
            Span<byte> bytes = stackalloc byte[32];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        private static string HashToken(string raw)
        {
            var bytes = Encoding.UTF8.GetBytes(raw);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }
}
