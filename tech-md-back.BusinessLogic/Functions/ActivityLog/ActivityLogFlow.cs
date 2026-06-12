using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.ActivityLog;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Context;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Functions.ActivityLog
{
    public class ActivityLogFlow : ActivityLogActions, IActivityLogAction
    {
        public ActivityLogFlow(AppDbContext context, IMapper mapper)
            : base(context, mapper)
        {
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetByUserAsyncAction(int userId)
        {
            return await ExecuteGetByUserAsyncAction(userId);
        }

        public async Task<ActivityLogResponseData> CreateAsyncAction(string action, int userId, string type)
        {
            return await ExecuteCreateAsyncAction(action, userId, type);
        }

        public async Task<ActivityLogResponseData?> UpdateAsyncAction(int id, ActivityLogUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
