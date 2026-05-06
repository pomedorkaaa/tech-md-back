using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.User
{
    public class UserLoginData
    {
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
