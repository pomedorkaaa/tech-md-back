using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Conversation.Shared;

namespace tech_md_back.Models.Conversation
{
    public class ConversationCreateData
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
        [Required]
        public JobInfoDto JobInfo { get; set; } = new JobInfoDto();
    }
}
