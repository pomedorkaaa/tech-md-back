using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.Task;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ITaskAction
    {
        Task<IEnumerable<TaskResponseData>> GetAllAsyncAction();
        Task<TaskResponseData?> GetByIdAsyncAction(int id);
        Task<TaskResponseData> CreateAsyncAction(TaskCreateData data);
        Task<TaskResponseData?> UpdateAsyncAction(int id, TaskUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
