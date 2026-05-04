using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Services
{
    public interface ITestResultService
    {
        Task<IEnumerable<TestResultResponseData>> GetAllAsync();
        Task<TestResultResponseData?> GetByIdAsync(int id);
        Task<TestResultResponseData> CreateAsync(TestResultCreateData data);
        Task<TestResultResponseData?> UpdateAsync(int id, TestResultUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class TestResultService : ITestResultService
    {
        private readonly IRepository<TestResult> _repository;
        private readonly IMapper _mapper;

        public TestResultService(IRepository<TestResult> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TestResultResponseData>> GetAllAsync()
        {
            var results = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<TestResultResponseData>>(results);
        }

        public async Task<TestResultResponseData?> GetByIdAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);
            return result == null ? null : _mapper.Map<TestResultResponseData>(result);
        }

        public async Task<TestResultResponseData> CreateAsync(TestResultCreateData data)
        {
            var result = _mapper.Map<TestResult>(data);
            var created = await _repository.CreateAsync(result);
            return _mapper.Map<TestResultResponseData>(created);
        }

        public async Task<TestResultResponseData?> UpdateAsync(int id, TestResultUpdateData data)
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
            return _mapper.Map<TestResultResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
