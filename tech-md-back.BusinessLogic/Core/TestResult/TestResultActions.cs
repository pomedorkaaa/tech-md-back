using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Core.TestResult
{
    public class TestResultActions
    {
        protected readonly ITestResultRepository _repository;
        protected readonly IMapper _mapper;

        public TestResultActions(ITestResultRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<TestResultResponseData>> ExecuteGetAllAsyncAction()
        {
            var results = await _repository.GetAllWithUserAsync();
            return _mapper.Map<IEnumerable<TestResultResponseData>>(results);
        }

        protected async Task<TestResultResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var result = await _repository.GetByIdWithUserAsync(id);
            return result == null ? null : _mapper.Map<TestResultResponseData>(result);
        }

        protected async Task<TestResultResponseData> ExecuteCreateAsyncAction(TestResultCreateData data)
        {
            var result = _mapper.Map<Domain.Entities.TestResult>(data);
            var created = await _repository.CreateAsync(result);
            var withUser = await _repository.GetByIdWithUserAsync(created.Id) ?? created;
            return _mapper.Map<TestResultResponseData>(withUser);
        }

        protected async Task<TestResultResponseData?> ExecuteUpdateAsyncAction(int id, TestResultUpdateData data)
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null) return null;

            if (data.Score != null) result.Score = data.Score.Value;
            if (data.MaxScore != null) result.MaxScore = data.MaxScore.Value;
            if (data.PassedTests != null) result.PassedTests = data.PassedTests.Value;
            if (data.TotalTests != null) result.TotalTests = data.TotalTests.Value;
            if (data.TimeSpent != null) result.TimeSpent = data.TimeSpent;
            if (data.Language != null) result.Language = data.Language;

            var updated = await _repository.UpdateAsync(result);
            var withUser = await _repository.GetByIdWithUserAsync(updated.Id) ?? updated;
            return _mapper.Map<TestResultResponseData>(withUser);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
