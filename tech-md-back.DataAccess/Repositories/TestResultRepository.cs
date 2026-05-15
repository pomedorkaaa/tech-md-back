using Microsoft.EntityFrameworkCore;
using tech_md_back.DataAccess.Context;
using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public class TestResultRepository : Repository<TestResult>, ITestResultRepository
    {
        public TestResultRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<TestResult>> GetAllWithUserAsync()
        {
            return await _dbSet
                .Include(r => r.User)
                .ToListAsync();
        }

        public async Task<TestResult?> GetByIdWithUserAsync(int id)
        {
            return await _dbSet
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }
    }
}
