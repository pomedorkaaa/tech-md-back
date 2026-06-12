using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Interface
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

        System.Threading.Tasks.Task RequestPasswordResetAsync(string email, string frontendBaseUrl);
        Task<bool> ResetPasswordAsync(string rawToken, string newPassword);
    }
}
