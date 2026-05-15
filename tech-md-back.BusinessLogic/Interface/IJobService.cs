using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IJobService
    {
        Task<IEnumerable<JobResponseData>> GetAllAsync();
        Task<JobResponseData?> GetByIdAsync(int id);
        Task<IEnumerable<JobResponseData>> SearchAsync(string query);
        Task<JobResponseData> CreateAsync(JobCreateData data);
        Task<JobResponseData?> UpdateAsync(int id, JobUpdateData data);
        Task<bool> DeleteAsync(int id);
    }
}
