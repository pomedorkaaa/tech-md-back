using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IActivityLogService
    {
        Task<IEnumerable<ActivityLogResponseData>> GetAllAsync();
        Task<ActivityLogResponseData?> GetByIdAsync(int id);
        Task<ActivityLogResponseData> CreateAsync(string action, int userId, string type);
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
                Type = Enum.Parse<Domain.Enums.ActivityType>(type, true)
            };
            var created = await _repository.CreateAsync(log);
            return _mapper.Map<ActivityLogResponseData>(created);
        }
    }
}
