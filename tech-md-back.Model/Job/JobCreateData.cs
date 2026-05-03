using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Job.Shared;

namespace tech_md_back.Models.Job
{
    public class JobCreateData
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string Location { get; set; } = string.Empty;
        public SalaryDto Salary { get; set; } = new SalaryDto();
        public string Experience { get; set; } = string.Empty;
        
        [DefaultValue("FullTime")]
        [RegularExpression(@"^(FullTime|PartTime|Remote|Hybrid|Contract|Internship)$", ErrorMessage = "Invalid Type. Allowed: FullTime, PartTime, Remote, Hybrid, Contract, Internship")]
        public string Type { get; set; } = "FullTime";
        
        public string Description { get; set; } = string.Empty;
        public string[] Requirements { get; set; } = Array.Empty<string>();
        public string[] Benefits { get; set; } = Array.Empty<string>();
        public string[] TechStack { get; set; } = Array.Empty<string>();
        
        public TestTaskDto? TestTask { get; set; }
        public bool IsHot { get; set; }
    }
}
