using tech_md_back.Models.Task;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ITaskService
    {
        System.Threading.Tasks.Task<IEnumerable<TaskResponseData>> GetAllAsync();
        System.Threading.Tasks.Task<TaskResponseData?> GetByIdAsync(int id);
        System.Threading.Tasks.Task<TaskResponseData> CreateAsync(TaskCreateData data);
        System.Threading.Tasks.Task<TaskResponseData?> UpdateAsync(int id, TaskUpdateData data);
        System.Threading.Tasks.Task<bool> DeleteAsync(int id);
    }
}
