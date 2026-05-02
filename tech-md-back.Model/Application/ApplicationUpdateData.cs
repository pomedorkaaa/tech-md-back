using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.Application
{
    public class ApplicationUpdateData
    {
        [RegularExpression(@"^(Pending|Reviewed|Interview|Offer|Rejected)$", ErrorMessage = "Invalid Status. Allowed: Pending, Reviewed, Interview, Offer, Rejected")]
        public string? Status { get; set; }
        public double? TestScore { get; set; }
    }
}
