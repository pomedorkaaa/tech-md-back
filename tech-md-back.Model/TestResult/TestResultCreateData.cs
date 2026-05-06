using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.TestResult
{
    public class TestResultCreateData
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int TaskId { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public double Score { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public double MaxScore { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int PassedTests { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int TotalTests { get; set; }
        [Required]
        public string TimeSpent { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Language { get; set; } = string.Empty;
    }
}
