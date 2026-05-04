namespace tech_md_back.Models.TestResult
{
    public class TestResultUpdateData
    {
        public double? Score { get; set; }
        public double? MaxScore { get; set; }
        public int? PassedTests { get; set; }
        public int? TotalTests { get; set; }
        public string? TimeSpent { get; set; }
        public string? Language { get; set; }
    }
}
