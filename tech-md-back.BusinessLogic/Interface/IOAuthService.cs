using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Interface
{
    public interface IOAuthService
    {
        /// <summary>Build the provider's authorization URL for the OAuth code flow.</summary>
        string BuildAuthorizationUrl(string provider, string? state = null);

        /// <summary>Exchange an OAuth code for our JWT, creating/finding the user as needed.</summary>
        System.Threading.Tasks.Task<AuthResponseData> HandleCallbackAsync(string provider, string code);
    }
}
