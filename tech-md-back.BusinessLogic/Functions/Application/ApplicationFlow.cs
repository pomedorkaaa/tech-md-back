using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Application;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Functions.Application
{
    public class ApplicationFlow : ApplicationActions, IApplicationAction
    {
        public ApplicationFlow(IApplicationRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<ApplicationResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async Task<IEnumerable<ApplicationResponseData>> GetByUserAsyncAction(int userId)
        {
            return await ExecuteGetByUserAsyncAction(userId);
        }

        public async Task<ApplicationResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<ApplicationResponseData> CreateAsyncAction(ApplicationCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<ApplicationResponseData?> UpdateStatusAsyncAction(int id, ApplicationUpdateData data)
        {
            return await ExecuteUpdateStatusAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
