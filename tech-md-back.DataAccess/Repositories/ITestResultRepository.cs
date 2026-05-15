using tech_md_back.Domain.Entities;

namespace tech_md_back.DataAccess.Repositories
{
    public interface ITestResultRepository : IRepository<TestResult>
    {
        Task<IEnumerable<TestResult>> GetAllWithUserAsync();
        Task<TestResult?> GetByIdWithUserAsync(int id);
    }
}
