using tech_md_back.Models.User.Shared;

namespace tech_md_back.Models.User
{
    public class UserUpdateData
    {
        public string? Email { get; set; }
        public ProfileDto? Profile { get; set; }
    }
}
