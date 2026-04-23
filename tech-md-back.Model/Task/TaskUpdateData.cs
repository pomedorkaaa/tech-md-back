namespace tech_md_back.Models.Task
{
    public class TaskUpdateData
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Difficulty { get; set; }
        public string? Category { get; set; }
        public string? Tags { get; set; }
        public string? CompanyName { get; set; }
        public string? Position { get; set; }
        public string? Examples { get; set; }
        public string? Constraints { get; set; }
        public int? SolvedCount { get; set; }
        public string? Language { get; set; }
    }
}
