using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Application;

namespace tech_md_back.BusinessLogic.Core.Application
{
    public class ApplicationActions
    {
        protected readonly IApplicationRepository _repository;
        protected readonly IMapper _mapper;

        public ApplicationActions(IApplicationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<ApplicationResponseData>> ExecuteGetAllAsyncAction()
        {
            var applications = await _repository.GetAllWithRelatedAsync();
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        protected async Task<IEnumerable<ApplicationResponseData>> ExecuteGetByUserAsyncAction(int userId)
        {
            var applications = await _repository.GetByUserIdAsync(userId);
            return _mapper.Map<IEnumerable<ApplicationResponseData>>(applications);
        }

        protected async Task<ApplicationResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var application = await _repository.GetByIdWithRelatedAsync(id);
            return application == null ? null : _mapper.Map<ApplicationResponseData>(application);
        }

        protected async Task<ApplicationResponseData> ExecuteCreateAsyncAction(ApplicationCreateData data)
        {
            var application = _mapper.Map<Domain.Entities.Application>(data);
            var created = await _repository.CreateAsync(application);
            var withRelated = await _repository.GetByIdWithRelatedAsync(created.Id) ?? created;
            return _mapper.Map<ApplicationResponseData>(withRelated);
        }

        protected async Task<ApplicationResponseData?> ExecuteUpdateStatusAsyncAction(int id, ApplicationUpdateData data)
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null) return null;

            if (data.Status != null) application.Status = Enum.Parse<ApplicationStatus>(data.Status, true);
            if (data.TestScore != null) application.TestScore = data.TestScore;

            await _repository.UpdateAsync(application);
            var withRelated = await _repository.GetByIdWithRelatedAsync(application.Id) ?? application;
            return _mapper.Map<ApplicationResponseData>(withRelated);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var application = await _repository.GetByIdAsync(id);
            if (application == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
