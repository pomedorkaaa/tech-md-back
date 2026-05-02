using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponseData>> GetAllAsync();
        Task<UserResponseData?> GetByIdAsync(int id);
        Task<UserResponseData> RegisterAsync(UserRegisterData data);
        Task<UserResponseData?> LoginAsync(UserLoginData data);
        Task<UserResponseData?> UpdateAsync(int id, UserUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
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

        public async Task<UserResponseData> RegisterAsync(UserRegisterData data)
        {
            var existing = await _userRepository.GetByUsernameAsync(data.Username);
            if (existing != null)
                throw new InvalidOperationException("User already exists");

            var user = _mapper.Map<User>(data);
            var created = await _userRepository.CreateAsync(user);
            return _mapper.Map<UserResponseData>(created);
        }

        public async Task<UserResponseData?> LoginAsync(UserLoginData data)
        {
            var user = await _userRepository.GetByUsernameAsync(data.Username);
            if (user == null || user.Password != data.Password)
                return null;

            return _mapper.Map<UserResponseData>(user);
        }

        public async Task<UserResponseData?> UpdateAsync(int id, UserUpdateData data)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            if (data.Email != null) user.Email = data.Email;
            if (data.Title != null) user.Title = data.Title;
            if (data.Location != null) user.Location = data.Location;
            if (data.Avatar != null) user.Avatar = data.Avatar;
            if (data.CodingScore != null) user.CodingScore = data.CodingScore;
            if (data.SolvedTasks != null) user.SolvedTasks = data.SolvedTasks;
            if (data.Rank != null) user.Rank = data.Rank;
            if (data.Verified != null) user.Verified = data.Verified.Value;

            var updated = await _userRepository.UpdateAsync(user);
            return _mapper.Map<UserResponseData>(updated);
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
