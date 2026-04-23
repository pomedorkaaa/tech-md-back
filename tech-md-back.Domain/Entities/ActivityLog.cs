using tech_md_back.Domain.Enums;

namespace tech_md_back.Domain.Entities
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public ActivityType Type { get; set; }
    }
}
