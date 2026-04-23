namespace tech_md_back.Models.ActivityLog
{
    public class ActivityLogResponseData
    {
        public int Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } = string.Empty;
    }
}
