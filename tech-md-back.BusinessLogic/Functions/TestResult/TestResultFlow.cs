using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.TestResult;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Functions.TestResult
{
    public class TestResultFlow : TestResultActions, ITestResultAction
    {
        public TestResultFlow(ITestResultRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        public async Task<IEnumerable<TestResultResponseData>> GetAllAsyncAction()
        {
            return await ExecuteGetAllAsyncAction();
        }

        public async Task<TestResultResponseData?> GetByIdAsyncAction(int id)
        {
            return await ExecuteGetByIdAsyncAction(id);
        }

        public async Task<TestResultResponseData> CreateAsyncAction(TestResultCreateData data)
        {
            return await ExecuteCreateAsyncAction(data);
        }

        public async Task<TestResultResponseData?> UpdateAsyncAction(int id, TestResultUpdateData data)
        {
            return await ExecuteUpdateAsyncAction(id, data);
        }

        public async Task<bool> DeleteAsyncAction(int id)
        {
            return await ExecuteDeleteAsyncAction(id);
        }
    }
}
