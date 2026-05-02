using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.Task
{
    public class TaskCreateData
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [DefaultValue("Easy")]
        [RegularExpression(@"^(Easy|Medium|Hard)$", ErrorMessage = "Invalid Difficulty. Allowed: Easy, Medium, Hard")]
        public string Difficulty { get; set; } = "Easy";
        public string Category { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public string? Position { get; set; }
        public string Examples { get; set; } = string.Empty;
        public string Constraints { get; set; } = string.Empty;
        public string? Language { get; set; }
    }
}
