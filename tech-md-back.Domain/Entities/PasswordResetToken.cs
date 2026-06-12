namespace tech_md_back.Domain.Entities
{
    /// <summary>
    /// One-time token issued when a user requests a password reset.
    /// Stored hashed; the raw token only lives in the email link.
    /// </summary>
    public class PasswordResetToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        /// <summary>SHA-256 hash of the raw token (hex string).</summary>
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
    }
}
