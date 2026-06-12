using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Core.Company
{
    public class CompanyActions
    {
        protected readonly ICompanyRepository _repository;
        protected readonly IMapper _mapper;

        public CompanyActions(ICompanyRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        protected async Task<IEnumerable<CompanyResponseData>> ExecuteGetAllAsyncAction()
        {
            var companies = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyResponseData>>(companies);
        }

        protected async Task<CompanyResponseData?> ExecuteGetByIdAsyncAction(int id)
        {
            var company = await _repository.GetByIdAsync(id);
            return company == null ? null : _mapper.Map<CompanyResponseData>(company);
        }

        protected async Task<CompanyResponseData> ExecuteCreateAsyncAction(CompanyCreateData data)
        {
            CompanyValidator.ValidateCreate(data);
            var company = _mapper.Map<Domain.Entities.Company>(data);
            var created = await _repository.CreateAsync(company);
            return _mapper.Map<CompanyResponseData>(created);
        }

        protected async Task<CompanyResponseData?> ExecuteUpdateAsyncAction(int id, CompanyUpdateData data)
        {
            CompanyValidator.ValidateUpdate(data);
            var company = await _repository.GetByIdAsync(id);
            if (company == null) return null;

            _mapper.Map(data, company);
            var updated = await _repository.UpdateAsync(company);
            return _mapper.Map<CompanyResponseData>(updated);
        }

        protected async Task<bool> ExecuteDeleteAsyncAction(int id)
        {
            var company = await _repository.GetByIdAsync(id);
            if (company == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
