namespace tech_md_back.BusinessLogic.Structure
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }
}
