using AutoMapper;
using Microsoft.EntityFrameworkCore;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Enums;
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

        public async Task<ActivityLogResponseData> CreateAsync(string action, int userId, string type)
        {
            var log = new Domain.Entities.ActivityLog
            {
                Action = action,
                UserId = userId,
                Timestamp = DateTime.Now,
                Type = Enum.Parse<ActivityType>(type, true)
            };
            _context.ActivityLogs.Add(log);
            await _context.SaveChangesAsync();

            var created = await _context.ActivityLogs
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == log.Id) ?? log;

            return _mapper.Map<ActivityLogResponseData>(created);
        }

        public async Task<ActivityLogResponseData?> UpdateAsync(int id, ActivityLogUpdateData data)
        {
            var log = await _context.ActivityLogs.FindAsync(id);
            if (log == null) return null;

            if (data.Action != null) log.Action = data.Action;
            if (data.Type != null) log.Type = Enum.Parse<ActivityType>(data.Type, true);

            await _context.SaveChangesAsync();

            var updated = await _context.ActivityLogs
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.Id == log.Id) ?? log;

            return _mapper.Map<ActivityLogResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var log = await _context.ActivityLogs.FindAsync(id);
            if (log == null) return false;

            _context.ActivityLogs.Remove(log);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
