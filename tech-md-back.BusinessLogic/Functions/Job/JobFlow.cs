using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Job;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Functions.Job
{
    public class JobFlow : JobActions, IJobAction
    {
        public JobFlow(IJobRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<JobResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async Task<JobResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<IEnumerable<JobResponseData>> SearchAsyncAction(string query)
        {
            return await ExecuteSearchAsyncAction(query);
        }

        public async Task<JobResponseData> CreateAsyncAction(JobCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<JobResponseData?> UpdateAsyncAction(int id, JobUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
