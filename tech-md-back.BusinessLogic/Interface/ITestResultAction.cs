using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface ITestResultAction
    {
        Task<IEnumerable<TestResultResponseData>> GetAllAsyncAction();
        Task<TestResultResponseData?> GetByIdAsyncAction(int id);
        Task<TestResultResponseData> CreateAsyncAction(TestResultCreateData data);
        Task<TestResultResponseData?> UpdateAsyncAction(int id, TestResultUpdateData data);
        Task<bool> DeleteAsyncAction(int id);
    }
}
