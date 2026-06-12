using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IActivityLogService
    {
        Task<IEnumerable<ActivityLogResponseData>> GetAllAsync();
        Task<IEnumerable<ActivityLogResponseData>> GetByUserAsync(int userId);
        Task<ActivityLogResponseData> CreateAsync(string action, int userId, string type);
        Task<ActivityLogResponseData?> UpdateAsync(int id, ActivityLogUpdateData data);
        Task<bool> DeleteAsync(int id);
    }
}
