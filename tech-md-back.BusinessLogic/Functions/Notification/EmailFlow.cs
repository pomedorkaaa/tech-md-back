using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using tech_md_back.BusinessLogic.Core.Notification;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;

namespace tech_md_back.BusinessLogic.Functions.Notification
{
    public class EmailFlow : EmailActions, IEmailAction
    {
        public EmailFlow(IOptions<EmailOptions> options, ILogger<EmailFlow> logger)
            : base(options, logger)
        {
        }

        public async System.Threading.Tasks.Task SendEmailAsyncAction(string to, string subject, string body)
        {
            await ExecuteSendEmailAsyncAction(to, subject, body);
        }
    }
}
