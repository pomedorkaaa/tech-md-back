using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.Task
{
    public class TaskUpdateData
    {
        [MaxLength(200)]
        public string? Title { get; set; }
        [MaxLength(5000)]
        public string? Description { get; set; }
        [RegularExpression(@"^(Easy|Medium|Hard)$", ErrorMessage = "Invalid Difficulty. Allowed: Easy, Medium, Hard")]
        public string? Difficulty { get; set; }
        [MaxLength(100)]
        public string? Category { get; set; }
        public string? Tags { get; set; }
        [MaxLength(200)]
        public string? CompanyName { get; set; }
        [MaxLength(200)]
        public string? Position { get; set; }
        public string? Examples { get; set; }
        public string? Constraints { get; set; }
        [Range(0, int.MaxValue)]
        public int? SolvedCount { get; set; }
        [MaxLength(50)]
        public string? Language { get; set; }
        [MaxLength(100)]
        public string? FunctionName { get; set; }
        public string? DefaultCode { get; set; }
        public string? TestCases { get; set; }
    }
}
