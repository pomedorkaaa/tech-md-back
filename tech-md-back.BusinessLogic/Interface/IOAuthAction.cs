using System.Threading.Tasks;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IOAuthAction
    {
        string BuildAuthorizationUrlAction(string provider, string? state = null);
        Task<AuthResponseData> HandleCallbackAsyncAction(string provider, string code);
    }
}
