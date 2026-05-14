using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Functions.TestResult
{
    public class TestResultService : ITestResultService
    {
        private readonly IRepository<Domain.Entities.TestResult> _repository;
        private readonly IMapper _mapper;

        public TestResultService(IRepository<Domain.Entities.TestResult> repository, IMapper mapper)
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
            var result = _mapper.Map<Domain.Entities.TestResult>(data);
            var created = await _repository.CreateAsync(result);
            return _mapper.Map<TestResultResponseData>(created);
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
