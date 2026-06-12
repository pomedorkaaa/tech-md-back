using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ITestResultService
    {
        Task<IEnumerable<TestResultResponseData>> GetAllAsync();
        Task<TestResultResponseData?> GetByIdAsync(int id);
        Task<TestResultResponseData> CreateAsync(TestResultCreateData data);
        Task<TestResultResponseData?> UpdateAsync(int id, TestResultUpdateData data);
        Task<bool> DeleteAsync(int id);
    }
}
