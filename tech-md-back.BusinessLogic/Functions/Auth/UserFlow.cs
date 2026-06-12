using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using tech_md_back.BusinessLogic.Core.Auth;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Functions.Auth
{
    public class UserFlow : UserActions, IUserAction
    {
        public UserFlow(
            IUserRepository userRepository,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            IEmailAction emailAction,
            AppDbContext db)
            : base(userRepository, mapper, passwordHasher, tokenService, emailAction, db)
        {
        }

        public async Task<IEnumerable<UserResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async Task<UserResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<AuthResponseData> RegisterAsyncAction(UserRegisterData data)
        {
            return await ExecuteRegisterAsyncAction(data);
        }

        public async Task<AuthResponseData?> LoginAsyncAction(UserLoginData data)
        {
            return await ExecuteLoginAsyncAction(data);
        }

        public async Task<UserResponseData?> UpdateAsyncAction(int id, UserUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> ChangePasswordAsyncAction(int userId, string currentPassword, string newPassword)
        {
            return await ExecuteChangePasswordAsyncAction(userId, currentPassword, newPassword);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }

        public async System.Threading.Tasks.Task RequestPasswordResetAsyncAction(string email, string frontendBaseUrl)
        {
            await ExecuteRequestPasswordResetAsyncAction(email, frontendBaseUrl);
        }

        public async Task<bool> ResetPasswordAsyncAction(string rawToken, string newPassword)
        {
            return await ExecuteResetPasswordAsyncAction(rawToken, newPassword);
        }
    }
}
