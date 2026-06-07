using Microsoft.AspNetCore.Identity;

namespace ECommerceAPI.DAL
{
    public class ApplicationRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}
