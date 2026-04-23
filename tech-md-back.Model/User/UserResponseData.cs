namespace tech_md_back.Models.User
{
    public class UserResponseData
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Location { get; set; }
        public string? Avatar { get; set; }
        public int? CodingScore { get; set; }
        public int? SolvedTasks { get; set; }
        public string? Rank { get; set; }
        public bool Verified { get; set; }
        public DateTime RegisteredOn { get; set; }
    }
}
