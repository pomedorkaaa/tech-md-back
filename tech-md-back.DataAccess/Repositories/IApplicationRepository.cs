using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public interface IApplicationRepository : IRepository<Application>
    {
        Task<IEnumerable<Application>> GetByUserIdAsync(int userId);
        Task<IEnumerable<Application>> GetByJobIdAsync(int jobId);
        Task<IEnumerable<Application>> GetAllWithRelatedAsync();
        Task<Application?> GetByIdWithRelatedAsync(int id);
    }
}
