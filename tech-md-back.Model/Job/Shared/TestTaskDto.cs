namespace tech_md_back.Models.Job.Shared
{
    public class TestTaskDto
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public int? TimeLimit { get; set; }
    }
}
