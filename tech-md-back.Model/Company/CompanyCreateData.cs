using System.ComponentModel.DataAnnotations;
using tech_md_back.Models.Company.Shared;

namespace tech_md_back.Models.Company
{
    public class CompanyCreateData
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        public string? Logo { get; set; }
        [MaxLength(2000)]
        public string? Description { get; set; }
        [Required]
        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;
        public StatsDto Stats { get; set; } = new StatsDto();
        [Url]
        public string? Website { get; set; }
        public string[] TechStack { get; set; } = Array.Empty<string>();
    }
}
