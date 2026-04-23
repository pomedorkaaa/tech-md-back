namespace tech_md_back.Models.Company
{
    public class CompanyUpdateData
    {
        public string? Name { get; set; }
        public string? Logo { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? EmployeesCount { get; set; }
        public double? Rating { get; set; }
        public string? Website { get; set; }
        public string? TechStack { get; set; }
        public int? OpenPositions { get; set; }
    }
}
