using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyResponseData>> GetAllAsync();
        Task<CompanyResponseData?> GetByIdAsync(int id);
        Task<CompanyResponseData> CreateAsync(CompanyCreateData data);
        Task<CompanyResponseData?> UpdateAsync(int id, CompanyUpdateData data);
        Task<bool> DeleteAsync(int id);
    }
}
