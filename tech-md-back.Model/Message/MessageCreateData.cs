using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Message.Shared;

namespace tech_md_back.Models.Message
{
    public class MessageCreateData
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int ConversationId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int SenderId { get; set; }
        [Required]
        [MaxLength(5000)]
        public string Content { get; set; } = string.Empty;
        public CodeDto Code { get; set; } = new CodeDto();
    }
}
