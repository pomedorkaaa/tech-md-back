using tech_md_back.Models.Conversation.Shared;

namespace tech_md_back.Models.Conversation
{
    public class ConversationCreateData
    {
        public int UserId { get; set; }
        public JobInfoDto JobInfo { get; set; } = new JobInfoDto();
    }
}
