namespace tech_md_back.Models.Message
{
    public class MessageResponseData
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public int SenderId { get; set; }
        public string? SenderName { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public bool IsCode { get; set; }
        public string? CodeLanguage { get; set; }
    }
}
