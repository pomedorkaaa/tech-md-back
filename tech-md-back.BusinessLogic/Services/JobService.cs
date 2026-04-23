using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IJobService
    {
        Task<IEnumerable<JobResponseData>> GetAllAsync();
        Task<JobResponseData?> GetByIdAsync(int id);
        Task<IEnumerable<JobResponseData>> SearchAsync(string query);
        Task<JobResponseData> CreateAsync(JobCreateData data);
        Task<JobResponseData?> UpdateAsync(int id, JobUpdateData data);
        Task<bool> DeleteAsync(int id);
    }

    public class JobService : IJobService
    {
        private readonly IJobRepository _jobRepository;
        private readonly IMapper _mapper;

        public JobService(IJobRepository jobRepository, IMapper mapper)
        {
            _jobRepository = jobRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<JobResponseData>> GetAllAsync()
        {
            var jobs = await _jobRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<JobResponseData>>(jobs);
        }

        public async Task<JobResponseData?> GetByIdAsync(int id)
        {
            var job = await _jobRepository.GetWithCompanyAsync(id);
            return job == null ? null : _mapper.Map<JobResponseData>(job);
        }

        public async Task<IEnumerable<JobResponseData>> SearchAsync(string query)
        {
            var jobs = await _jobRepository.SearchAsync(query);
            return _mapper.Map<IEnumerable<JobResponseData>>(jobs);
        }

        public async Task<JobResponseData> CreateAsync(JobCreateData data)
        {
            var job = _mapper.Map<Job>(data);
            var created = await _jobRepository.CreateAsync(job);
            return _mapper.Map<JobResponseData>(created);
        }

        public async Task<JobResponseData?> UpdateAsync(int id, JobUpdateData data)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null) return null;

            _mapper.Map(data, job);
            var updated = await _jobRepository.UpdateAsync(job);
            return _mapper.Map<JobResponseData>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null) return false;
            await _jobRepository.DeleteAsync(id);
            return true;
        }
    }
}
