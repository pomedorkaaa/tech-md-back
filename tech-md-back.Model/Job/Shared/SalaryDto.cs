namespace tech_md_back.Models.Job.Shared
{
    public class SalaryDto
    {
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public string Currency { get; set; } = "MDL";
    }
}
