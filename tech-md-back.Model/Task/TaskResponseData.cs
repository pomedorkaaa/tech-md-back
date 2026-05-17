namespace tech_md_back.Models.Task
{
    public class TaskResponseData
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public string? CompanyName { get; set; }
        public string? Position { get; set; }
        public string Examples { get; set; } = string.Empty;
        public string Constraints { get; set; } = string.Empty;
        public int SolvedCount { get; set; }
        public string? Language { get; set; }
        public string? FunctionName { get; set; }
        public string? DefaultCode { get; set; }
        public string? TestCases { get; set; }
    }
}
