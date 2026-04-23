namespace tech_md_back.Models.Job
{
    public class JobUpdateData
    {
        public string? Title { get; set; }
        public int? CompanyId { get; set; }
        public string? Location { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? SalaryCurrency { get; set; }
        public string? Experience { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Benefits { get; set; }
        public string? TechStack { get; set; }
        public string? TestTaskType { get; set; }
        public string? TestTaskTitle { get; set; }
        public string? TestTaskDescription { get; set; }
        public string? TestTaskDifficulty { get; set; }
        public int? TestTaskTimeLimit { get; set; }
        public bool? IsHot { get; set; }
    }
}
