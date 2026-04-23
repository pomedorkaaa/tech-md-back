namespace tech_md_back.Models.Conversation
{
    public class ConversationResponseData
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public bool Unread { get; set; }
        public string? Avatar { get; set; }
    }
}
