using tech_md_back.Domain.Enums;

namespace tech_md_back.Domain.Entities
{
    public class Job
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public string Location { get; set; } = string.Empty;
        public decimal SalaryMin { get; set; }
        public decimal SalaryMax { get; set; }
        public string SalaryCurrency { get; set; } = "MDL";
        public string Experience { get; set; } = string.Empty;
        public JobType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Requirements { get; set; } = string.Empty;
        public string Benefits { get; set; } = string.Empty;
        public string TechStack { get; set; } = string.Empty;
        public TestTaskType? TestTaskType { get; set; }
        public string? TestTaskTitle { get; set; }
        public string? TestTaskDescription { get; set; }
        public Difficulty? TestTaskDifficulty { get; set; }
        public int? TestTaskTimeLimit { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsHot { get; set; }
        public int ApplicantsCount { get; set; }

        public Company Company { get; set; } = null!;
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
