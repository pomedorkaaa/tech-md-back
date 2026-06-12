using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;

namespace tech_md_back.API.Controllers
{
    /// <summary>
    /// OAuth2 authorization-code flow for Google and GitHub.
    /// Frontend hits /api/auth/{provider} to get the redirect URL,
    /// then sends the returned code back to /api/auth/{provider}/callback.
    /// </summary>
    [Route("api/auth")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IOAuthService _oauthService;
        private readonly OAuthOptions _options;

        public AuthController(IOAuthService oauthService, IOptions<OAuthOptions> options)
        {
            _oauthService = oauthService;
            _options = options.Value;
        }

        /// <summary>Returns the provider-specific authorization URL the SPA should redirect to.</summary>
        [HttpGet("{provider}/url")]
        public IActionResult GetAuthorizationUrl(string provider, [FromQuery] string? state = null)
        {
            try
            {
                var url = _oauthService.BuildAuthorizationUrl(provider, state);
                return Ok(new { url });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        /// <summary>Exchanges the OAuth code for our JWT and user payload.</summary>
        [HttpPost("{provider}/callback")]
        public async Task<IActionResult> Callback(string provider, [FromBody] OAuthCallbackRequest body)
        {
            if (string.IsNullOrEmpty(body.Code))
                return BadRequest(new { Message = "Authorization code is required." });

            try
            {
                var result = await _oauthService.HandleCallbackAsync(provider, body.Code);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (HttpRequestException ex)
            {
                return BadRequest(new { Message = "OAuth provider rejected the request: " + ex.Message });
            }
        }

        /// <summary>Lightweight metadata for the SPA: tells which providers are configured.</summary>
        [HttpGet("providers")]
        public IActionResult Providers()
        {
            return Ok(new
            {
                google = !string.IsNullOrEmpty(_options.Google.ClientId),
                github = !string.IsNullOrEmpty(_options.GitHub.ClientId),
            });
        }
    }

    public class OAuthCallbackRequest
    {
        public string Code { get; set; } = string.Empty;
        public string? State { get; set; }
    }
}
