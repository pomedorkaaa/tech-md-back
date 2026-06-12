using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IApplicationService
    {
        Task<IEnumerable<ApplicationResponseData>> GetAllAsync();
        Task<IEnumerable<ApplicationResponseData>> GetByUserAsync(int userId);
        Task<ApplicationResponseData?> GetByIdAsync(int id);
        Task<ApplicationResponseData> CreateAsync(ApplicationCreateData data);
        Task<ApplicationResponseData?> UpdateStatusAsync(int id, ApplicationUpdateData data);
        Task<bool> DeleteAsync(int id);
    }
}
