using AutoMapper;
using Microsoft.EntityFrameworkCore;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Models.User;
using tech_md_back.Models.ActivityLog;

namespace tech_md_back.BusinessLogic.Functions.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IJobRepository _jobRepository;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AdminService(
            IUserRepository userRepository,
            ICompanyRepository companyRepository,
            IJobRepository jobRepository,
            AppDbContext context,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _companyRepository = companyRepository;
            _jobRepository = jobRepository;
            _context = context;
            _mapper = mapper;
        }

        public async System.Threading.Tasks.Task<IEnumerable<UserResponseData>> GetUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseData>>(users);
        }

        public async System.Threading.Tasks.Task<AdminStatisticsResponse> GetStatisticsAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var companies = await _companyRepository.GetAllAsync();
            var jobs = await _jobRepository.GetAllAsync();
            var totalApplications = await _context.Applications.CountAsync();
            var totalLogs = await _context.ActivityLogs.CountAsync();

            return new AdminStatisticsResponse
            {
                TotalUsers = users.Count(),
                TotalCompanies = companies.Count(),
                TotalJobs = jobs.Count(),
                TotalApplications = totalApplications,
                TotalActivityLogs = totalLogs
            };
        }

        public async System.Threading.Tasks.Task<bool> BlockUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.Verified = false;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async System.Threading.Tasks.Task<IEnumerable<ActivityLogResponseData>> GetActivityLogsAsync()
        {
            var logs = await _context.ActivityLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();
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
