using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.ActivityLog;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Core.Admin
{
    public class AdminActions
    {
        protected readonly IUserRepository _userRepository;
        protected readonly ICompanyRepository _companyRepository;
        protected readonly IJobRepository _jobRepository;
        protected readonly AppDbContext _context;
        protected readonly IMapper _mapper;

        public AdminActions(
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

        protected async Task<IEnumerable<UserResponseData>> ExecuteGetUsersAsyncAction()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserResponseData>>(users);
        }

        protected async Task<AdminStatisticsResponse> ExecuteGetStatisticsAsyncAction()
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

        protected async Task<bool> ExecuteBlockUserAsyncAction(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null) return false;

            user.Verified = false;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        protected async Task<IEnumerable<ActivityLogResponseData>> ExecuteGetActivityLogsAsyncAction()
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
