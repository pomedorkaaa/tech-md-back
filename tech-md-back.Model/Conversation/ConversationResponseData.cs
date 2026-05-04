using tech_md_back.Models.Conversation.Shared;

namespace tech_md_back.Models.Conversation
{
    public class ConversationResponseData
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public JobInfoDto JobInfo { get; set; } = new JobInfoDto();
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageTime { get; set; }
        public bool Unread { get; set; }
        public string? Avatar { get; set; }
    }
}
