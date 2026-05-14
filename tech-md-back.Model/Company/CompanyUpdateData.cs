using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Company.Shared;

namespace tech_md_back.Models.Company
{
    public class CompanyUpdateData
    {
        [MaxLength(200)]
        public string? Name { get; set; }
        public string? Logo { get; set; }
        [MaxLength(2000)]
        public string? Description { get; set; }
        [MaxLength(200)]
        public string? Location { get; set; }
        public StatsDto? Stats { get; set; }
        [Url]
        public string? Website { get; set; }
        public string[]? TechStack { get; set; }
    }
}
