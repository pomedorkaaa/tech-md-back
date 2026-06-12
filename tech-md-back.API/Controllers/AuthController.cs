using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;

namespace tech_md_back.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        private readonly IOAuthAction _oauthAction;
        private readonly OAuthOptions _options;

        public AuthController(IOAuthAction oauthAction, IOptions<OAuthOptions> options)
        {
            _oauthAction = oauthAction;
            _options = options.Value;
        }

        [HttpGet("{provider}/url")]
        public IActionResult GetAuthorizationUrl(string provider, [FromQuery] string? state = null)
        {
            try
            {
                var url = _oauthAction.BuildAuthorizationUrlAction(provider, state);
                return Ok(new { url });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("{provider}/callback")]
        public async Task<IActionResult> Callback(string provider, [FromBody] OAuthCallbackRequest body)
        {
            if (string.IsNullOrEmpty(body.Code))
                return BadRequest(new { Message = "Authorization code is required." });

            try
            {
                var result = await _oauthAction.HandleCallbackAsyncAction(provider, body.Code);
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
