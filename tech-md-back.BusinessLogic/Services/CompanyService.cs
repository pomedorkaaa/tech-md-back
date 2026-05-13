using AutoMapper;
using tech_md_back.BusinessLogic.Validators;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Company;

namespace tech_md_back.BusinessLogic.Services
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyResponseData>> GetAllAsync();
        Task<CompanyResponseData?> GetByIdAsync(int id);
        Task<CompanyResponseData> CreateAsync(CompanyCreateData data);
        Task<CompanyResponseData?> UpdateAsync(int id, CompanyUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;
        private readonly IMapper _mapper;

        public CompanyService(ICompanyRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CompanyResponseData>> GetAllAsync()
        {
            var companies = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyResponseData>>(companies);
        }

        public async Task<CompanyResponseData?> GetByIdAsync(int id)
        {
            var company = await _repository.GetByIdAsync(id);
            return company == null ? null : _mapper.Map<CompanyResponseData>(company);
        }

        public async Task<CompanyResponseData> CreateAsync(CompanyCreateData data)
        {
            CompanyValidator.ValidateCreate(data);
            var company = _mapper.Map<Company>(data);
            var created = await _repository.CreateAsync(company);
            return _mapper.Map<CompanyResponseData>(created);
        }

        public async Task<CompanyResponseData?> UpdateAsync(int id, CompanyUpdateData data)
        {
            CompanyValidator.ValidateUpdate(data);
            var company = await _repository.GetByIdAsync(id);
            if (company == null) return null;

            _mapper.Map(data, company);
            var updated = await _repository.UpdateAsync(company);
            return _mapper.Map<CompanyResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var company = await _repository.GetByIdAsync(id);
            if (company == null) return false;
            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
