namespace tech_md_back.BusinessLogic.Services.Auth
{
    public interface ITokenService
    {
        string GenerateToken(int userId, string username, string role);
    }
}
