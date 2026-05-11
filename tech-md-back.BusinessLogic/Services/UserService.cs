using AutoMapper;
using tech_md_back.BusinessLogic.Services.Auth;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseData>> GetAllAsync();
        Task<UserResponseData?> GetByIdAsync(int id);
        Task<AuthResponseData> RegisterAsync(UserRegisterData data);
        Task<AuthResponseData?> LoginAsync(UserLoginData data);
        Task<UserResponseData?> UpdateAsync(int id, UserUpdateData data);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> DeleteAsync(int id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public UserService(
            IUserRepository userRepository,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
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

            return new AuthResponseData
            {
                Token = token,
                User = _mapper.Map<UserResponseData>(created)
            };
        }

        public async Task<AuthResponseData?> LoginAsync(UserLoginData data)
        {
            var user = await _userRepository.GetByUsernameAsync(data.Username);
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
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;
            await _userRepository.DeleteAsync(id);
            return true;
        }
    }
}
