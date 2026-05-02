using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public interface IJobRepository : IRepository<Job>
    {
        Task<Job?> GetWithCompanyAsync(int id);
        Task<IEnumerable<Job>> GetAllWithCompanyAsync();
        Task<IEnumerable<Job>> SearchAsync(string query);
    }
}
