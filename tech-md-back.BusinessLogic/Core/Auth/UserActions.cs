using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Core.Auth
{
    public class UserActions
    {
        protected readonly IUserRepository _userRepository;
        protected readonly IMapper _mapper;
        protected readonly IPasswordHasher _passwordHasher;
        protected readonly ITokenService _tokenService;
        protected readonly IEmailAction _emailAction;
        protected readonly AppDbContext _db;

        public UserActions(
            IUserRepository userRepository,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IEmailAction emailAction,
            AppDbContext db)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _emailAction = emailAction;
            _db = db;
        }

        protected async Task<IEnumerable<UserResponseData>> ExecuteGetAllAsyncAction()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseData>>(users);
        }

        protected async Task<UserResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : _mapper.Map<UserResponseData>(user);
        }

        protected async Task<AuthResponseData> ExecuteRegisterAsyncAction(UserRegisterData data)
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

            _ = _emailAction.SendEmailAsyncAction(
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

        protected async Task<AuthResponseData?> ExecuteLoginAsyncAction(UserLoginData data)
        {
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

        protected async Task<UserResponseData?> ExecuteUpdateAsyncAction(int id, UserUpdateData data)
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

        protected async Task<bool> ExecuteChangePasswordAsyncAction(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            if (!_passwordHasher.Verify(currentPassword, user.Password))
                return false;

            user.Password = _passwordHasher.Hash(newPassword);
            await _userRepository.UpdateAsync(user);

            _ = _emailAction.SendEmailAsyncAction(
                user.Email,
                "Your TechMoldova password was changed",
                $"<h2>Hi, {user.Username}!</h2>" +
                "<p>Your password was just changed. If this was you, no action is needed.</p>" +
                "<p>If you didn't make this change, please reset your password immediately or contact support.</p>" +
                "<p>— The TechMoldova team</p>");

            return true;
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            var email = user.Email;
            var username = user.Username;

            await _userRepository.DeleteAsync(id);

            _ = _emailAction.SendEmailAsyncAction(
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

        protected async System.Threading.Tasks.Task ExecuteRequestPasswordResetAsyncAction(string email, string frontendBaseUrl)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                return;
            }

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
            await _emailAction.SendEmailAsyncAction(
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

        protected async Task<bool> ExecuteResetPasswordAsyncAction(string rawToken, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(rawToken)) return false;

            var hash = HashToken(rawToken);
            var token = await _db.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == hash);

            if (token == null) return false;
            if (token.UsedAt != null) return false;
            if (token.ExpiresAt < DateTime.UtcNow) return false;

            if (_passwordHasher.Verify(newPassword, token.User.Password))
                throw new InvalidOperationException("New password cannot be the same as your current password.");

            token.User.Password = _passwordHasher.Hash(newPassword);
            token.UsedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            _ = _emailAction.SendEmailAsyncAction(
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
