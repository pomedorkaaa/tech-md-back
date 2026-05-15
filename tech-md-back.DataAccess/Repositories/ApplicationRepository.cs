using Microsoft.EntityFrameworkCore;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class ApplicationRepository : Repository<Application>, IApplicationRepository
    {
        public ApplicationRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Application>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Application>> GetByJobIdAsync(int jobId)
        {
            return await _dbSet
                .Include(a => a.User)
                .Where(a => a.JobId == jobId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Application>> GetAllWithRelatedAsync()
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .ToListAsync();
        }

        public async Task<Application?> GetByIdWithRelatedAsync(int id)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
