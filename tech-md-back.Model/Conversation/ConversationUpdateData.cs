namespace tech_md_back.Models.Conversation
{
    public class ConversationUpdateData
    {
        public string? LastMessage { get; set; }
        public DateTime? LastMessageTime { get; set; }
        public bool? Unread { get; set; }
    }
}
