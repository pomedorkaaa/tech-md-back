using tech_md_back.Models.User;
using tech_md_back.Models.ActivityLog;
using tech_md_back.BusinessLogic.Functions.Admin;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IAdminService
    {
        System.Threading.Tasks.Task<IEnumerable<UserResponseData>> GetUsersAsync();
        System.Threading.Tasks.Task<AdminStatisticsResponse> GetStatisticsAsync();
        System.Threading.Tasks.Task<bool> BlockUserAsync(int userId);
        System.Threading.Tasks.Task<IEnumerable<ActivityLogResponseData>> GetActivityLogsAsync();
    }
}
