namespace tech_md_back.Domain.Entities
{
    public class Conversation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public bool Unread { get; set; }
        public string? Avatar { get; set; }

        public User User { get; set; } = null!;
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
