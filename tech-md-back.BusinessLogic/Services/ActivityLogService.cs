using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IActivityLogService
    {
        Task<IEnumerable<ActivityLogResponseData>> GetAllAsync();
        Task<ActivityLogResponseData?> GetByIdAsync(int id);
        Task<ActivityLogResponseData> CreateAsync(string action, int userId, string type);
        Task<ActivityLogResponseData?> UpdateAsync(int id, ActivityLogUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class ActivityLogService : IActivityLogService
    {
        private readonly IRepository<ActivityLog> _repository;
        private readonly IMapper _mapper;

        public ActivityLogService(IRepository<ActivityLog> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetAllAsync()
        {
            var logs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }

        public async Task<ActivityLogResponseData?> GetByIdAsync(int id)
        {
            var log = await _repository.GetByIdAsync(id);
            return log == null ? null : _mapper.Map<ActivityLogResponseData>(log);
        }

        public async Task<ActivityLogResponseData> CreateAsync(string action, int userId, string type)
        {
            var log = new ActivityLog
            {
                Action = action,
                UserId = userId,
                Timestamp = DateTime.Now,
                Type = Enum.Parse<ActivityType>(type, true)
            };
            var created = await _repository.CreateAsync(log);
            return _mapper.Map<ActivityLogResponseData>(created);
        }

        public async Task<ActivityLogResponseData?> UpdateAsync(int id, ActivityLogUpdateData data)
        {
            var log = await _repository.GetByIdAsync(id);
            if (log == null) return null;

            if (data.Action != null) log.Action = data.Action;
            if (data.Type != null) log.Type = Enum.Parse<ActivityType>(data.Type, true);

            var updated = await _repository.UpdateAsync(log);
            return _mapper.Map<ActivityLogResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var log = await _repository.GetByIdAsync(id);
            if (log == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
