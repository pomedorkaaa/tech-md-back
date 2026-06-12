using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Core.ActivityLog
{
    public class ActivityLogActions
    {
        protected readonly AppDbContext _context;
        protected readonly IMapper _mapper;

        public ActivityLogActions(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<ActivityLogResponseData>> ExecuteGetAllAsyncAction()
        {
            var logs = await _context.ActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }

        protected async Task<IEnumerable<ActivityLogResponseData>> ExecuteGetByUserAsyncAction(int userId)
        {
            var logs = await _context.ActivityLogs
                .Include(l => l.User)
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }

        protected async Task<ActivityLogResponseData> ExecuteCreateAsyncAction(string action, int userId, string type)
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

        protected async Task<ActivityLogResponseData?> ExecuteUpdateAsyncAction(int id, ActivityLogUpdateData data)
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

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var log = await _context.ActivityLogs.FindAsync(id);
            if (log == null) return false;

            _context.ActivityLogs.Remove(log);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
