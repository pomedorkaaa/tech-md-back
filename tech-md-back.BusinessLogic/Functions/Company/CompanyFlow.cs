using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Company;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Functions.Company
{
    public class CompanyFlow : CompanyActions, ICompanyAction
    {
        public CompanyFlow(ICompanyRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<CompanyResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async Task<CompanyResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<CompanyResponseData> CreateAsyncAction(CompanyCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<CompanyResponseData?> UpdateAsyncAction(int id, CompanyUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
