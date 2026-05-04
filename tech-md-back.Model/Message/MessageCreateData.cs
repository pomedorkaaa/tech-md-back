using tech_md_back.Models.Message.Shared;

namespace tech_md_back.Models.Message
{
    public class MessageCreateData
    {
        public int ConversationId { get; set; }
        public int SenderId { get; set; }
        public string Content { get; set; } = string.Empty;
        public CodeDto Code { get; set; } = new CodeDto();
    }
}
