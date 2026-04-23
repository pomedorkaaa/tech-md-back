namespace tech_md_back.Models.Job
{
    public class JobCreateData
    {
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal SalaryMin { get; set; }
        public decimal SalaryMax { get; set; }
        public string SalaryCurrency { get; set; } = "MDL";
        public string Experience { get; set; } = string.Empty;
        public string Type { get; set; } = "FullTime";
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;
        public string TechStack { get; set; } = string.Empty;
        public string? TestTaskType { get; set; }
        public string? TestTaskTitle { get; set; }
        public string? TestTaskDescription { get; set; }
        public string? TestTaskDifficulty { get; set; }
        public int? TestTaskTimeLimit { get; set; }
        public bool IsHot { get; set; }
    }
}
