using Microsoft.AspNetCore.Authorization;

namespace tech_md_back.API.Attributes
{
    public class AdminModAttribute : AuthorizeAttribute
    {
        public AdminModAttribute()
        {
            Roles = "Admin,Moderator";
        }
    }
}
