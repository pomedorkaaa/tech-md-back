using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Functions.ActivityLog
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly IRepository<tech_md_back.Domain.Entities.ActivityLog> _repository;
        private readonly IMapper _mapper;

        public ActivityLogService(IRepository<tech_md_back.Domain.Entities.ActivityLog> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<IEnumerable<ActivityLogResponseData>> GetAllAsync()
        {
            var logs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }

        public async System.Threading.Tasks.Task<IEnumerable<ActivityLogResponseData>> GetByUserAsync(int userId)
        {
            var logs = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(
                logs.Where(l => l.UserId == userId));
        }
    }
}
