namespace tech_md_back.Models.TestResult
{
    public class TestResultCreateData
    {
        public int UserId { get; set; }
        public int TaskId { get; set; }
        public double Score { get; set; }
        public double MaxScore { get; set; }
        public int PassedTests { get; set; }
        public int TotalTests { get; set; }
        public string TimeSpent { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
    }
}
