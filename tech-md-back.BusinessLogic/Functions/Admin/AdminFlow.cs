using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Admin;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.ActivityLog;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Functions.Admin
{
    public class AdminFlow : AdminActions, IAdminAction
    {
        public AdminFlow(
            IUserRepository userRepository,
            ICompanyRepository companyRepository,
            IJobRepository jobRepository,
            AppDbContext context,
            IMapper mapper)
            : base(userRepository, companyRepository, jobRepository, context, mapper)
        {
        }

        public async Task<IEnumerable<UserResponseData>> GetUsersAsyncAction()
        {
            return await ExecuteGetUsersAsyncAction();
        }

        public async Task<AdminStatisticsResponse> GetStatisticsAsyncAction()
        {
            return await ExecuteGetStatisticsAsyncAction();
        }

        public async Task<bool> BlockUserAsyncAction(int userId)
        {
            return await ExecuteBlockUserAsyncAction(userId);
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetActivityLogsAsyncAction()
        {
            return await ExecuteGetActivityLogsAsyncAction();
        }
    }
}
