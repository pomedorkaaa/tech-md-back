using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IJobAction
    {
        Task<IEnumerable<JobResponseData>> GetAllAsyncAction();
        Task<JobResponseData?> GetByIdAsyncAction(int id);
        Task<IEnumerable<JobResponseData>> SearchAsyncAction(string query);
        Task<JobResponseData> CreateAsyncAction(JobCreateData data);
        Task<JobResponseData?> UpdateAsyncAction(int id, JobUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
