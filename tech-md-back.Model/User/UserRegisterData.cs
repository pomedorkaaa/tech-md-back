namespace tech_md_back.Models.User
{
    public class UserRegisterData
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Candidate";
    }
}
