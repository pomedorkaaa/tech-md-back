using tech_md_back.BusinessLogic.Interface;

namespace tech_md_back.BusinessLogic.Functions.Notification
{
    public class EmailService : IEmailService
    {
        public System.Threading.Tasks.Task SendEmailAsync(string to, string subject, string body)
        {
            return System.Threading.Tasks.Task.CompletedTask;
        }
    }
}
