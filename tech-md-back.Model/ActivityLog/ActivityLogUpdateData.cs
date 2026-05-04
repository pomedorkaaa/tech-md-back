using System.ComponentModel.DataAnnotations;

namespace tech_md_back.Models.ActivityLog
{
    public class ActivityLogUpdateData
    {
        public string? Action { get; set; }
        [RegularExpression(@"^(Create|Update|Delete|Login|System)$", ErrorMessage = "Invalid Type. Allowed: Create, Update, Delete, Login, System")]
        public string? Type { get; set; }
    }
}
