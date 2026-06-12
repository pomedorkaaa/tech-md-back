namespace tech_md_back.BusinessLogic.Structure
{
    /// <summary>
    /// OAuth provider configuration block (used for Google and GitHub).
    /// Bound from the "OAuth:Google" / "OAuth:GitHub" config sections.
    /// </summary>
    public class OAuthProviderOptions
    {
        public string ClientId { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        /// <summary>Frontend URL the OAuth provider redirects back to after consent.</summary>
        public string RedirectUri { get; set; } = string.Empty;
    }

    public class OAuthOptions
    {
        public OAuthProviderOptions Google { get; set; } = new();
        public OAuthProviderOptions GitHub { get; set; } = new();
    }
}
