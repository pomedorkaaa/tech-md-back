namespace tech_md_back.Domain.Entities
{
    public class TestResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TaskId { get; set; }
        public double Score { get; set; }
        public double MaxScore { get; set; }
        public int PassedTests { get; set; }
        public int TotalTests { get; set; }
        public string TimeSpent { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string Language { get; set; } = string.Empty;

        public User User { get; set; } = null!;
        public TaskEntity Task { get; set; } = null!;
    }
}
