using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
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
            var jobs = await _jobRepository.GetAllWithCompanyAsync();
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

            if (data.Title != null) job.Title = data.Title;
            if (data.CompanyId != null) job.CompanyId = data.CompanyId.Value;
            if (data.Location != null) job.Location = data.Location;
            if (data.SalaryMin != null) job.SalaryMin = data.SalaryMin.Value;
            if (data.SalaryMax != null) job.SalaryMax = data.SalaryMax.Value;
            if (data.SalaryCurrency != null) job.SalaryCurrency = data.SalaryCurrency;
            if (data.Experience != null) job.Experience = data.Experience;
            if (data.Type != null) job.Type = Enum.Parse<JobType>(data.Type, true);
            if (data.Description != null) job.Description = data.Description;
            if (data.Requirements != null) job.Requirements = data.Requirements;
            if (data.Benefits != null) job.Benefits = data.Benefits;
            if (data.TechStack != null) job.TechStack = data.TechStack;
            if (data.TestTaskType != null) job.TestTaskType = Enum.Parse<TestTaskType>(data.TestTaskType, true);
            if (data.TestTaskTitle != null) job.TestTaskTitle = data.TestTaskTitle;
            if (data.TestTaskDescription != null) job.TestTaskDescription = data.TestTaskDescription;
            if (data.TestTaskDifficulty != null) job.TestTaskDifficulty = Enum.Parse<Difficulty>(data.TestTaskDifficulty, true);
            if (data.TestTaskTimeLimit != null) job.TestTaskTimeLimit = data.TestTaskTimeLimit;
            if (data.IsHot != null) job.IsHot = data.IsHot.Value;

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
