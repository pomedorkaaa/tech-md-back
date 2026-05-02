using Microsoft.EntityFrameworkCore;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class JobRepository : Repository<Job>, IJobRepository
    {
        public JobRepository(AppDbContext context) : base(context) { }

        public async Task<Job?> GetWithCompanyAsync(int id)
        {
            return await _dbSet.Include(j => j.Company).FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<IEnumerable<Job>> GetAllWithCompanyAsync()
        {
            return await _dbSet.Include(j => j.Company).ToListAsync();
        }

        public async Task<IEnumerable<Job>> SearchAsync(string query)
        {
            return await _dbSet.Include(j => j.Company)
                .Where(j => j.Title.Contains(query) || j.Description.Contains(query))
                .ToListAsync();
        }
    }
}
