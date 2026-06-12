using AutoMapper;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Core.Auth;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Functions.Auth
{
    public class OAuthFlow : OAuthActions, IOAuthAction
    {
        public OAuthFlow(
            IOptions<OAuthOptions> options,
            IUserRepository userRepository,
            ITokenService tokenService,
            IMapper mapper,
            IHttpClientFactory httpClientFactory,
            IEmailService emailService)
            : base(options, userRepository, tokenService, mapper, httpClientFactory, emailService)
        {
        }

        public string BuildAuthorizationUrlAction(string provider, string? state = null)
        {
            return ExecuteBuildAuthorizationUrlAction(provider, state);
        }

        public async Task<AuthResponseData> HandleCallbackAsyncAction(string provider, string code)
        {
            return await ExecuteHandleCallbackAsyncAction(provider, code);
        }
    }
}
