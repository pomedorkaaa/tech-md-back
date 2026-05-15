namespace tech_md_back.BusinessLogic.Interface
{
    public interface IEmailService
    {
        System.Threading.Tasks.Task SendEmailAsync(string to, string subject, string body);
    }
}
