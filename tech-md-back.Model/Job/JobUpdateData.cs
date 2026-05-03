using System;
using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Job.Shared;

namespace tech_md_back.Models.Job
{
    public class JobUpdateData
    {
        public string? Title { get; set; }
        public int? CompanyId { get; set; }
        public string? Location { get; set; }
        public SalaryDto? Salary { get; set; }
        public string? Experience { get; set; }
        
        [RegularExpression(@"^(FullTime|PartTime|Remote|Hybrid|Contract|Internship)$", ErrorMessage = "Invalid Type. Allowed: FullTime, PartTime, Remote, Hybrid, Contract, Internship")]
        public string? Type { get; set; }
        
        public string? Description { get; set; }
        public string[]? Requirements { get; set; }
        public string[]? Benefits { get; set; }
        public string[]? TechStack { get; set; }
        
        public TestTaskDto? TestTask { get; set; }
        public bool? IsHot { get; set; }
    }
}
