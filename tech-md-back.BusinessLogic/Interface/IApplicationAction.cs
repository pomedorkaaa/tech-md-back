using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IApplicationAction
    {
        Task<IEnumerable<ApplicationResponseData>> GetAllAsyncAction();
        Task<IEnumerable<ApplicationResponseData>> GetByUserAsyncAction(int userId);
        Task<ApplicationResponseData?> GetByIdAsyncAction(int id);
        Task<ApplicationResponseData> CreateAsyncAction(ApplicationCreateData data);
        Task<ApplicationResponseData?> UpdateStatusAsyncAction(int id, ApplicationUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
