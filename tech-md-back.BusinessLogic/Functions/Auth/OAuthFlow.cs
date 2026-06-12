using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AutoMapper;
using Microsoft.Extensions.Options;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Structure;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using tech_md_back.Domain.Enums;
using tech_md_back.Models.User;

namespace tech_md_back.BusinessLogic.Functions.Auth
{
    /// <summary>
    /// OAuth authorization-code flow for Google and GitHub.
    /// Creates a TechMoldova account on first login and reuses it on subsequent logins.
    /// </summary>
    public class OAuthService : IOAuthService
    {
        private readonly OAuthOptions _options;
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IMapper _mapper;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IEmailService _emailService;

        public OAuthService(
            IOptions<OAuthOptions> options,
            IUserRepository userRepository,
            ITokenService tokenService,
            IMapper mapper,
            IHttpClientFactory httpClientFactory,
            IEmailService emailService)
        {
            _options = options.Value;
            _userRepository = userRepository;
            _tokenService = tokenService;
            _mapper = mapper;
            _httpClientFactory = httpClientFactory;
            _emailService = emailService;
        }

        public string BuildAuthorizationUrl(string provider, string? state = null)
        {
            provider = provider.ToLowerInvariant();
            var s = string.IsNullOrEmpty(state) ? Guid.NewGuid().ToString("N") : state;

            return provider switch
            {
                "google" => BuildGoogleUrl(s),
                "github" => BuildGitHubUrl(s),
                _ => throw new ArgumentException($"Unsupported OAuth provider: {provider}")
            };
        }

        public async System.Threading.Tasks.Task<AuthResponseData> HandleCallbackAsync(string provider, string code)
        {
            provider = provider.ToLowerInvariant();

            var profile = provider switch
            {
                "google" => await ExchangeGoogleAsync(code),
                "github" => await ExchangeGitHubAsync(code),
                _ => throw new ArgumentException($"Unsupported OAuth provider: {provider}")
            };

            if (string.IsNullOrEmpty(profile.Email))
                throw new InvalidOperationException("OAuth provider did not return an email address.");

            // Match by provider id first, then by email, then create a new user.
            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(u => u.AuthProvider == provider && u.ProviderUserId == profile.ProviderId)
                       ?? users.FirstOrDefault(u => u.Email.Equals(profile.Email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                user = new User
                {
                    Username = await GenerateUniqueUsernameAsync(profile.PreferredUsername ?? profile.Email!),
                    Email = profile.Email!,
                    Password = string.Empty, // OAuth users don't have a local password
                    Role = UserRole.Candidate,
                    Verified = true,
                    RegisteredOn = DateTime.UtcNow,
                    Avatar = profile.Avatar,
                    AuthProvider = provider,
                    ProviderUserId = profile.ProviderId,
                };
                user = await _userRepository.CreateAsync(user);

                _ = _emailService.SendEmailAsync(
                    user.Email,
                    "Welcome to TechMoldova!",
                    $"<h2>Hi, {user.Username}!</h2>" +
                    $"<p>You signed in via {Capitalize(provider)} and your account is ready.</p>" +
                    "<p>Browse jobs, solve coding challenges, and connect with companies.</p>" +
                    "<p>— The TechMoldova team</p>");
            }
            else if (string.IsNullOrEmpty(user.AuthProvider))
            {
                // Link existing local account to this OAuth provider.
                user.AuthProvider = provider;
                user.ProviderUserId = profile.ProviderId;
                if (string.IsNullOrEmpty(user.Avatar) && !string.IsNullOrEmpty(profile.Avatar))
                    user.Avatar = profile.Avatar;
                user = await _userRepository.UpdateAsync(user);
            }

            var token = _tokenService.GenerateToken(user.Id, user.Username, user.Role.ToString());
            return new AuthResponseData
            {
                Token = token,
                User = _mapper.Map<UserResponseData>(user)
            };
        }

        // ─── Google ──────────────────────────────────────────────

        private string BuildGoogleUrl(string state)
        {
            var g = _options.Google;
            if (string.IsNullOrEmpty(g.ClientId))
                throw new InvalidOperationException("Google OAuth is not configured (set OAuth:Google:ClientId).");

            var query = new Dictionary<string, string?>
            {
                ["client_id"] = g.ClientId,
                ["redirect_uri"] = g.RedirectUri,
                ["response_type"] = "code",
                ["scope"] = "openid email profile",
                ["access_type"] = "online",
                ["prompt"] = "select_account",
                ["state"] = state,
            };
            return "https://accounts.google.com/o/oauth2/v2/auth?" + ToQueryString(query);
        }

        private async Task<OAuthProfile> ExchangeGoogleAsync(string code)
        {
            var g = _options.Google;
            var http = _httpClientFactory.CreateClient();

            var tokenResponse = await http.PostAsync(
                "https://oauth2.googleapis.com/token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["code"] = code,
                    ["client_id"] = g.ClientId,
                    ["client_secret"] = g.ClientSecret,
                    ["redirect_uri"] = g.RedirectUri,
                    ["grant_type"] = "authorization_code",
                }));

            tokenResponse.EnsureSuccessStatusCode();
            var tokenJson = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>();
            var accessToken = tokenJson.GetProperty("access_token").GetString();

            var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://openidconnect.googleapis.com/v1/userinfo");
            userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var userResponse = await http.SendAsync(userRequest);
            userResponse.EnsureSuccessStatusCode();
            var info = await userResponse.Content.ReadFromJsonAsync<JsonElement>();

            return new OAuthProfile
            {
                ProviderId = info.GetProperty("sub").GetString() ?? string.Empty,
                Email = info.TryGetProperty("email", out var em) ? em.GetString() : null,
                PreferredUsername = info.TryGetProperty("name", out var nm) ? nm.GetString() : null,
                Avatar = info.TryGetProperty("picture", out var pic) ? pic.GetString() : null,
            };
        }

        // ─── GitHub ──────────────────────────────────────────────

        private string BuildGitHubUrl(string state)
        {
            var g = _options.GitHub;
            if (string.IsNullOrEmpty(g.ClientId))
                throw new InvalidOperationException("GitHub OAuth is not configured (set OAuth:GitHub:ClientId).");

            var query = new Dictionary<string, string?>
            {
                ["client_id"] = g.ClientId,
                ["redirect_uri"] = g.RedirectUri,
                ["scope"] = "read:user user:email",
                ["state"] = state,
                ["allow_signup"] = "true",
            };
            return "https://github.com/login/oauth/authorize?" + ToQueryString(query);
        }

        private async Task<OAuthProfile> ExchangeGitHubAsync(string code)
        {
            var g = _options.GitHub;
            var http = _httpClientFactory.CreateClient();
            http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            http.DefaultRequestHeaders.UserAgent.ParseAdd("TechMoldova-Auth/1.0");

            var tokenResponse = await http.PostAsync(
                "https://github.com/login/oauth/access_token",
                new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = g.ClientId,
                    ["client_secret"] = g.ClientSecret,
                    ["code"] = code,
                    ["redirect_uri"] = g.RedirectUri,
                }));
            tokenResponse.EnsureSuccessStatusCode();
            var tokenJson = await tokenResponse.Content.ReadFromJsonAsync<JsonElement>();
            var accessToken = tokenJson.GetProperty("access_token").GetString();

            // user info
            var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user");
            userRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var userResponse = await http.SendAsync(userRequest);
            userResponse.EnsureSuccessStatusCode();
            var userInfo = await userResponse.Content.ReadFromJsonAsync<JsonElement>();

            string? email = userInfo.TryGetProperty("email", out var em) ? em.GetString() : null;
            string? login = userInfo.TryGetProperty("login", out var ln) ? ln.GetString() : null;
            string? avatar = userInfo.TryGetProperty("avatar_url", out var av) ? av.GetString() : null;
            string id = userInfo.GetProperty("id").GetRawText();

            // GitHub may hide the public email - fetch the verified primary one.
            if (string.IsNullOrEmpty(email))
            {
                var emailsRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.github.com/user/emails");
                emailsRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var emailsResponse = await http.SendAsync(emailsRequest);
                if (emailsResponse.IsSuccessStatusCode)
                {
                    var emails = await emailsResponse.Content.ReadFromJsonAsync<JsonElement>();
                    foreach (var e in emails.EnumerateArray())
                    {
                        var primary = e.TryGetProperty("primary", out var p) && p.GetBoolean();
                        var verified = e.TryGetProperty("verified", out var v) && v.GetBoolean();
                        if (primary && verified)
                        {
                            email = e.GetProperty("email").GetString();
                            break;
                        }
                    }
                }
            }

            return new OAuthProfile
            {
                ProviderId = id,
                Email = email,
                PreferredUsername = login,
                Avatar = avatar,
            };
        }

        // ─── Helpers ─────────────────────────────────────────────

        private async Task<string> GenerateUniqueUsernameAsync(string seed)
        {
            var baseName = new string((seed ?? "user").Where(char.IsLetterOrDigit).ToArray());
            if (string.IsNullOrEmpty(baseName)) baseName = "user";
            if (baseName.Length > 40) baseName = baseName[..40];

            var candidate = baseName;
            int suffix = 0;
            while (await _userRepository.GetByUsernameAsync(candidate) != null)
            {
                suffix++;
                candidate = $"{baseName}{suffix}";
            }
            return candidate;
        }

        private static string ToQueryString(IDictionary<string, string?> query) =>
            string.Join("&", query
                .Where(kv => !string.IsNullOrEmpty(kv.Value))
                .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value!)}"));

        private static string Capitalize(string s) =>
            string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];

        private class OAuthProfile
        {
            public string ProviderId { get; set; } = string.Empty;
            public string? Email { get; set; }
            public string? PreferredUsername { get; set; }
            public string? Avatar { get; set; }
        }
    }
}
