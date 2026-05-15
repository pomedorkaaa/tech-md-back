using AutoMapper;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Functions.Application
{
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
            var applications = await _repository.GetAllWithRelatedAsync();
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        public async Task<IEnumerable<ApplicationResponseData>> GetByUserAsync(int userId)
        {
            var applications = await _repository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        public async Task<ApplicationResponseData?> GetByIdAsync(int id)
        {
            var application = await _repository.GetByIdWithRelatedAsync(id);
            return application == null ? null : _mapper.Map<ApplicationResponseData>(application);
        }

        public async Task<ApplicationResponseData> CreateAsync(ApplicationCreateData data)
        {
            var application = _mapper.Map<Domain.Entities.Application>(data);
            var created = await _repository.CreateAsync(application);
            var withRelated = await _repository.GetByIdWithRelatedAsync(created.Id) ?? created;
            return _mapper.Map<ApplicationResponseData>(withRelated);
        }

        public async Task<ApplicationResponseData?> UpdateStatusAsync(int id, ApplicationUpdateData data)
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null) return null;

            if (data.Status != null) application.Status = Enum.Parse<ApplicationStatus>(data.Status, true);
            if (data.TestScore != null) application.TestScore = data.TestScore;

            await _repository.UpdateAsync(application);
            var withRelated = await _repository.GetByIdWithRelatedAsync(application.Id) ?? application;
            return _mapper.Map<ApplicationResponseData>(withRelated);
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
