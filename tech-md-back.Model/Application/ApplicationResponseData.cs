namespace tech_md_back.Models.Application
{
    public class ApplicationResponseData
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int JobId { get; set; }
        public string? JobTitle { get; set; }
        public string? CompanyName { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public double? TestScore { get; set; }
    }
}
