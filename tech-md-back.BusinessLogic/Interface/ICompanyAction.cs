using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ICompanyAction
    {
        Task<IEnumerable<CompanyResponseData>> GetAllAsyncAction();
        Task<CompanyResponseData?> GetByIdAsyncAction(int id);
        Task<CompanyResponseData> CreateAsyncAction(CompanyCreateData data);
        Task<CompanyResponseData?> UpdateAsyncAction(int id, CompanyUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
