using tech_md_back.Domain.Enums;

namespace tech_md_back.Domain.Entities
{
    public class Application
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int JobId { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        public DateTime AppliedAt { get; set; }
        public double? TestScore { get; set; }

        public User User { get; set; } = null!;
        public Job Job { get; set; } = null!;
    }
}
