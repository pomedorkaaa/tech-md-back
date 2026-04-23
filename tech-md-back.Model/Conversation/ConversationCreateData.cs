namespace tech_md_back.Models.Conversation
{
    public class ConversationCreateData
    {
        public int UserId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
    }
}
