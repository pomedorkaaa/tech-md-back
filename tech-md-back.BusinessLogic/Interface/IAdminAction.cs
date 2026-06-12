using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Admin;
using tech_md_back.Models.ActivityLog;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IAdminAction
    {
        Task<IEnumerable<UserResponseData>> GetUsersAsyncAction();
        Task<AdminStatisticsResponse> GetStatisticsAsyncAction();
        Task<bool> BlockUserAsyncAction(int userId);
        Task<IEnumerable<ActivityLogResponseData>> GetActivityLogsAsyncAction();
    }
}
