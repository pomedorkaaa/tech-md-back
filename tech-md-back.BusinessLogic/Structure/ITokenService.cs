namespace tech_md_back.BusinessLogic.Structure
{
    public interface ITokenService
    {
        string GenerateToken(int userId, string username, string role);
    }
}
