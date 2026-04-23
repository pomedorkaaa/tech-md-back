using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Task;

namespace tech_md_back.BusinessLogic.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseData>> GetAllAsync();
        Task<TaskResponseData?> GetByIdAsync(int id);
        Task<TaskResponseData> CreateAsync(TaskCreateData data);
        Task<TaskResponseData?> UpdateAsync(int id, TaskUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class TaskService : ITaskService
    {
        private readonly IRepository<TaskEntity> _repository;
        private readonly IMapper _mapper;

        public TaskService(IRepository<TaskEntity> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskResponseData>> GetAllAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TaskResponseData>>(tasks);
        }

        public async Task<TaskResponseData?> GetByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            return task == null ? null : _mapper.Map<TaskResponseData>(task);
        }

        public async Task<TaskResponseData> CreateAsync(TaskCreateData data)
        {
            var task = _mapper.Map<TaskEntity>(data);
            var created = await _repository.CreateAsync(task);
            return _mapper.Map<TaskResponseData>(created);
        }

        public async Task<TaskResponseData?> UpdateAsync(int id, TaskUpdateData data)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return null;

            _mapper.Map(data, task);
            var updated = await _repository.UpdateAsync(task);
            return _mapper.Map<TaskResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
