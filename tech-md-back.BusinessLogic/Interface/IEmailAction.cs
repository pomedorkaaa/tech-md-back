using System.Threading.Tasks;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IEmailAction
    {
        Task SendEmailAsyncAction(string to, string subject, string body);
    }
}
