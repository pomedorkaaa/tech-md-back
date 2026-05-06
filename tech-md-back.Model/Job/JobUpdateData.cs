using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Job.Shared;

namespace tech_md_back.Models.Job
{
    public class JobUpdateData
    {
        [MaxLength(200)]
        public string? Title { get; set; }
        [Range(1, int.MaxValue)]
        public int? CompanyId { get; set; }
        [MaxLength(200)]
        public string? Location { get; set; }
        public SalaryDto? Salary { get; set; }
        [MaxLength(100)]
        public string? Experience { get; set; }
        
        [RegularExpression(@"^(FullTime|PartTime|Remote|Hybrid|Contract|Internship)$", ErrorMessage = "Invalid Type. Allowed: FullTime, PartTime, Remote, Hybrid, Contract, Internship")]
        public string? Type { get; set; }
        
        [MaxLength(5000)]
        public string? Description { get; set; }
        public string[]? Requirements { get; set; }
        public string[]? Benefits { get; set; }
        public string[]? TechStack { get; set; }
        
        public TestTaskDto? TestTask { get; set; }
        public bool? IsHot { get; set; }
    }
}
