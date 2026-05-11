using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.User
{
    public class ChangePasswordData
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }
}
