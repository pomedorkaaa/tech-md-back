using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IUserAction
    {
        Task<IEnumerable<UserResponseData>> GetAllAsyncAction();
        Task<UserResponseData?> GetByIdAsyncAction(int id);
        Task<AuthResponseData> RegisterAsyncAction(UserRegisterData data);
        Task<AuthResponseData?> LoginAsyncAction(UserLoginData data);
        Task<UserResponseData?> UpdateAsyncAction(int id, UserUpdateData data);
        Task<bool> ChangePasswordAsyncAction(int userId, string currentPassword, string newPassword);
        Task<bool> DeleteAsyncAction(int id);
        Task RequestPasswordResetAsyncAction(string email, string frontendBaseUrl);
        Task<bool> ResetPasswordAsyncAction(string rawToken, string newPassword);
    }
}
