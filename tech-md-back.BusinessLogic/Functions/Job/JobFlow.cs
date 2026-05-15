using AutoMapper;
using tech_md_back.BusinessLogic.Core.Job;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.Job;

namespace tech_md_back.BusinessLogic.Functions.Job
{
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
            JobValidator.ValidateCreate(data);
            var job = _mapper.Map<Domain.Entities.Job>(data);
            var created = await _jobRepository.CreateAsync(job);
            var withCompany = await _jobRepository.GetWithCompanyAsync(created.Id) ?? created;
            return _mapper.Map<JobResponseData>(withCompany);
        }

        public async Task<JobResponseData?> UpdateAsync(int id, JobUpdateData data)
        {
            JobValidator.ValidateUpdate(data);
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null) return null;

            if (data.Title != null) job.Title = data.Title;
            if (data.CompanyId != null) job.CompanyId = data.CompanyId.Value;
            if (data.Location != null) job.Location = data.Location;
            if (data.Salary != null) job.SalaryMin = data.Salary.Min;
            if (data.Salary != null) job.SalaryMax = data.Salary.Max;
            if (data.Salary?.Currency != null) job.SalaryCurrency = data.Salary.Currency;
            if (data.Experience != null) job.Experience = data.Experience;
            if (data.Type != null) job.Type = Enum.Parse<JobType>(data.Type, true);
            if (data.Description != null) job.Description = data.Description;
            if (data.Requirements != null) job.Requirements = string.Join(";", data.Requirements);
            if (data.Benefits != null) job.Benefits = string.Join(";", data.Benefits);
            if (data.TechStack != null) job.TechStack = string.Join(";", data.TechStack);
            if (data.TestTask?.Type != null) job.TestTaskType = Enum.Parse<TestTaskType>(data.TestTask.Type, true);
            if (data.TestTask?.Title != null) job.TestTaskTitle = data.TestTask.Title;
            if (data.TestTask?.Description != null) job.TestTaskDescription = data.TestTask.Description;
            if (data.TestTask?.Difficulty != null) job.TestTaskDifficulty = Enum.Parse<Difficulty>(data.TestTask.Difficulty, true);
            if (data.TestTask?.TimeLimit != null) job.TestTaskTimeLimit = data.TestTask.TimeLimit;
            if (data.IsHot != null) job.IsHot = data.IsHot.Value;

            await _jobRepository.UpdateAsync(job);
            var withCompany = await _jobRepository.GetWithCompanyAsync(job.Id) ?? job;
            return _mapper.Map<JobResponseData>(withCompany);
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
