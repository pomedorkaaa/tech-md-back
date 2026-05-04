using tech_md_back.Models.User.Shared;

namespace tech_md_back.Models.User
{
    public class UserResponseData
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public ProfileDto Profile { get; set; } = new ProfileDto();
        public DateTime RegisteredOn { get; set; }
    }
}
