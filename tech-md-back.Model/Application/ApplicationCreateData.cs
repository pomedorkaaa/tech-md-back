using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.Application
{
    public class ApplicationCreateData
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int JobId { get; set; }
    }
}
