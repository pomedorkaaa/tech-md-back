using System;
using tech_md_back.Models.Job.Shared;

namespace tech_md_back.Models.Job
{
    public class JobResponseData
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public CompanyDto Company { get; set; } = new CompanyDto();
        public string Location { get; set; } = string.Empty;
        public SalaryDto Salary { get; set; } = new SalaryDto();
        public string Experience { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string[] Requirements { get; set; } = Array.Empty<string>();
        public string[] Benefits { get; set; } = Array.Empty<string>();
        public string[] TechStack { get; set; } = Array.Empty<string>();
        public TestTaskDto? TestTask { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsHot { get; set; }
        public int ApplicantsCount { get; set; }
    }
}
