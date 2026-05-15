using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.TestResult;

namespace tech_md_back.BusinessLogic.Functions.TestResult
{
    public class TestResultService : ITestResultService
    {
        private readonly ITestResultRepository _repository;
        private readonly IMapper _mapper;

        public TestResultService(ITestResultRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TestResultResponseData>> GetAllAsync()
        {
            var results = await _repository.GetAllWithUserAsync();
            return _mapper.Map<IEnumerable<TestResultResponseData>>(results);
        }

        public async Task<TestResultResponseData?> GetByIdAsync(int id)
        {
            var result = await _repository.GetByIdWithUserAsync(id);
            return result == null ? null : _mapper.Map<TestResultResponseData>(result);
        }

        public async Task<TestResultResponseData> CreateAsync(TestResultCreateData data)
        {
            var result = _mapper.Map<Domain.Entities.TestResult>(data);
            var created = await _repository.CreateAsync(result);
            var withUser = await _repository.GetByIdWithUserAsync(created.Id) ?? created;
            return _mapper.Map<TestResultResponseData>(withUser);
        }
    }
}
