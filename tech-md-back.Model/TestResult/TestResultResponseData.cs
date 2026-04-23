namespace tech_md_back.Models.TestResult
{
    public class TestResultResponseData
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? CandidateName { get; set; }
        public string? CandidateRole { get; set; }
        public string? Avatar { get; set; }
        public int TaskId { get; set; }
        public double Score { get; set; }
        public double MaxScore { get; set; }
        public int PassedTests { get; set; }
        public int TotalTests { get; set; }
        public string TimeSpent { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string Language { get; set; } = string.Empty;
    }
}
