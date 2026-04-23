namespace tech_md_back.Domain.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Logo { get; set; }
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? EmployeesCount { get; set; }
        public double? Rating { get; set; }
        public string? Website { get; set; }
        public string? TechStack { get; set; }
        public int? OpenPositions { get; set; }

        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
