using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.SavedSnippet.Shared;

namespace tech_md_back.Models.SavedSnippet
{
    public class SavedSnippetCreateData
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
        [Required]
        [MaxLength(50)]
        public string Icon { get; set; } = string.Empty;
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public CodeInfoDto CodeInfo { get; set; } = new CodeInfoDto();
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;
    }
}
