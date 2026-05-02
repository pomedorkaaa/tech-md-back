using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IApplicationService
    {
        Task<IEnumerable<ApplicationResponseData>> GetAllAsync();
        Task<ApplicationResponseData?> GetByIdAsync(int id);
        Task<IEnumerable<ApplicationResponseData>> GetByUserIdAsync(int userId);
        Task<IEnumerable<ApplicationResponseData>> GetByJobIdAsync(int jobId);
        Task<ApplicationResponseData> CreateAsync(ApplicationCreateData data);
        Task<ApplicationResponseData?> UpdateAsync(int id, ApplicationUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class ApplicationService : IApplicationService
    {
        private readonly IApplicationRepository _repository;
        private readonly IMapper _mapper;

        public ApplicationService(IApplicationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ApplicationResponseData>> GetAllAsync()
        {
            var applications = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        public async Task<ApplicationResponseData?> GetByIdAsync(int id)
        {
            var application = await _repository.GetByIdAsync(id);
            return application == null ? null : _mapper.Map<ApplicationResponseData>(application);
        }

        public async Task<IEnumerable<ApplicationResponseData>> GetByUserIdAsync(int userId)
        {
            var applications = await _repository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        public async Task<IEnumerable<ApplicationResponseData>> GetByJobIdAsync(int jobId)
        {
            var applications = await _repository.GetByJobIdAsync(jobId);
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        public async Task<ApplicationResponseData> CreateAsync(ApplicationCreateData data)
        {
            var application = _mapper.Map<Application>(data);
            var created = await _repository.CreateAsync(application);
            return _mapper.Map<ApplicationResponseData>(created);
        }

        public async Task<ApplicationResponseData?> UpdateAsync(int id, ApplicationUpdateData data)
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null) return null;

            if (data.Status != null) application.Status = Enum.Parse<ApplicationStatus>(data.Status, true);
            if (data.TestScore != null) application.TestScore = data.TestScore;

            var updated = await _repository.UpdateAsync(application);
            return _mapper.Map<ApplicationResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
