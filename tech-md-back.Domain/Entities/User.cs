using tech_md_back.Domain.Enums;

namespace tech_md_back.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Candidate;
        public string? Title { get; set; }
        public string? Location { get; set; }
        public string? Avatar { get; set; }
        public int? CodingScore { get; set; }
        public int? SolvedTasks { get; set; }
        public string? Rank { get; set; }
        public bool Verified { get; set; }
        public DateTime RegisteredOn { get; set; }

        // OAuth provider info (null when classic registration)
        public string? AuthProvider { get; set; } // e.g. "google", "github"
        public string? ProviderUserId { get; set; }

        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<SavedSnippet> SavedSnippets { get; set; } = new List<SavedSnippet>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
