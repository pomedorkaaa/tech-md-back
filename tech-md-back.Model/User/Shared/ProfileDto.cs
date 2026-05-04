namespace tech_md_back.Models.User.Shared
{
    public class ProfileDto
    {
        public string? Title { get; set; }
        public string? Location { get; set; }
        public string? Avatar { get; set; }
        public int? CodingScore { get; set; }
        public int? SolvedTasks { get; set; }
        public string? Rank { get; set; }
        public bool Verified { get; set; }
    }
}
