using AutoMapper;
using Microsoft.EntityFrameworkCore;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Context;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Functions.ActivityLog
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ActivityLogService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetAllAsync()
        {
            var logs = await _context.ActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetByUserAsync(int userId)
        {
            var logs = await _context.ActivityLogs
                .Include(l => l.User)
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }
    }
}
