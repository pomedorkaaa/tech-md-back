using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.Task
{
    public class TaskCreateData
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        [Required]
        [MaxLength(5000)]
        public string Description { get; set; } = string.Empty;
        [DefaultValue("Easy")]
        [RegularExpression(@"^(Easy|Medium|Hard)$", ErrorMessage = "Invalid Difficulty. Allowed: Easy, Medium, Hard")]
        public string Difficulty { get; set; } = "Easy";
        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? CompanyName { get; set; }
        [MaxLength(200)]
        public string? Position { get; set; }
        public string Examples { get; set; } = string.Empty;
        public string Constraints { get; set; } = string.Empty;
        [MaxLength(50)]
        public string? Language { get; set; }
        [MaxLength(100)]
        public string? FunctionName { get; set; }
        public string? DefaultCode { get; set; }
        public string? TestCases { get; set; }
    }
}
