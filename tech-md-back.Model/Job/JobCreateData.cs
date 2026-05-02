using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.Job
{
    public class JobCreateData
    {
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal SalaryMin { get; set; }
        public decimal SalaryMax { get; set; }
        [DefaultValue("MDL")]
        public string SalaryCurrency { get; set; } = "MDL";
        public string Experience { get; set; } = string.Empty;
        [DefaultValue("FullTime")]
        [RegularExpression(@"^(FullTime|PartTime|Remote|Hybrid|Contract|Internship)$", ErrorMessage = "Invalid Type. Allowed: FullTime, PartTime, Remote, Hybrid, Contract, Internship")]
        public string Type { get; set; } = "FullTime";
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;
        public string TechStack { get; set; } = string.Empty;
        [RegularExpression(@"^(Algorithm|LiveCoding|Project|None)$", ErrorMessage = "Invalid TestTaskType. Allowed: Algorithm, LiveCoding, Project, None")]
        public string? TestTaskType { get; set; }
        public string? TestTaskTitle { get; set; }
        public string? TestTaskDescription { get; set; }
        [RegularExpression(@"^(Easy|Medium|Hard)$", ErrorMessage = "Invalid TestTaskDifficulty. Allowed: Easy, Medium, Hard")]
        public string? TestTaskDifficulty { get; set; }
        public int? TestTaskTimeLimit { get; set; }
        public bool IsHot { get; set; }
    }
}
