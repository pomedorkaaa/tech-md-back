using tech_md_back.Domain.Enums;

namespace tech_md_back.Domain.Entities
{
    public class TaskEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Difficulty Difficulty { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public string? Position { get; set; }
        public string Examples { get; set; } = string.Empty;
        public string Constraints { get; set; } = string.Empty;
        public int SolvedCount { get; set; }
        public string? Language { get; set; }

        // Sandbox-specific fields (executable challenge)
        public string? FunctionName { get; set; }
        public string? DefaultCode { get; set; }
        // JSON-encoded array of test cases: [{ "args": [...], "expected": ..., "label": "..." }]
        public string? TestCases { get; set; }

        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
    }
}
