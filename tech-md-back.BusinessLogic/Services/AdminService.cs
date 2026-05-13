using AutoMapper;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.User;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Services
{
    public interface IAdminService
    {
        Task<IEnumerable<UserResponseData>> GetUsersAsync();
        Task<AdminStatisticsResponse> GetStatisticsAsync();
        Task<bool> BlockUserAsync(int userId);
        Task<IEnumerable<ActivityLogResponseData>> GetActivityLogsAsync();
    }

    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IRepository<ActivityLog> _activityLogRepository;
        private readonly IMapper _mapper;

        public AdminService(
            IUserRepository userRepository,
            ICompanyRepository companyRepository,
            IJobRepository jobRepository,
            IRepository<ActivityLog> activityLogRepository,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _jobRepository = jobRepository;
            _activityLogRepository = activityLogRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserResponseData>> GetUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseData>>(users);
        }

        public async Task<AdminStatisticsResponse> GetStatisticsAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var companies = await _companyRepository.GetAllAsync();
            var jobs = await _jobRepository.GetAllAsync();
            var logs = await _activityLogRepository.GetAllAsync();

            return new AdminStatisticsResponse
            {
                TotalUsers = users.Count(),
                TotalCompanies = companies.Count(),
                TotalJobs = jobs.Count(),
                TotalApplications = jobs.Sum(j => j.ApplicantsCount),
                TotalActivityLogs = logs.Count()
            };
        }

        public async Task<bool> BlockUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.Verified = false;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<IEnumerable<ActivityLogResponseData>> GetActivityLogsAsync()
        {
            var logs = await _activityLogRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ActivityLogResponseData>>(logs);
        }
    }

    public class AdminStatisticsResponse
    {
        public int TotalUsers { get; set; }
        public int TotalCompanies { get; set; }
        public int TotalJobs { get; set; }
        public int TotalApplications { get; set; }
        public int TotalActivityLogs { get; set; }
    }
}
