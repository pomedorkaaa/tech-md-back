using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IActivityLogAction
    {
        Task<IEnumerable<ActivityLogResponseData>> GetAllAsyncAction();
        Task<IEnumerable<ActivityLogResponseData>> GetByUserAsyncAction(int userId);
        Task<ActivityLogResponseData> CreateAsyncAction(string action, int userId, string type);
        Task<ActivityLogResponseData?> UpdateAsyncAction(int id, ActivityLogUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
