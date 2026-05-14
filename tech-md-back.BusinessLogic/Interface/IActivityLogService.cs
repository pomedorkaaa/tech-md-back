using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IActivityLogService
    {
        Task<IEnumerable<ActivityLogResponseData>> GetAllAsync();
        Task<IEnumerable<ActivityLogResponseData>> GetByUserAsync(int userId);
    }
}
