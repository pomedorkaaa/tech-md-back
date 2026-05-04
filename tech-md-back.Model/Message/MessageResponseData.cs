using tech_md_back.Models.Message.Shared;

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
        public CodeDto Code { get; set; } = new CodeDto();
    }
}
