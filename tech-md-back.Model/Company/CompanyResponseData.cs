using System;
using tech_md_back.Models.Company.Shared;

namespace tech_md_back.Models.Company
{
    public class CompanyResponseData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Logo { get; set; }
        public string? Description { get; set; }
        public string Location { get; set; } = string.Empty;
        public StatsDto Stats { get; set; } = new StatsDto();
        public string? Website { get; set; }
        public string[] TechStack { get; set; } = Array.Empty<string>();
    }
}
