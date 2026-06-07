using Microsoft.AspNetCore.Identity;

namespace ECommerceAPI.DAL
{
    public class ApplicationUser : IdentityUser
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public string? ProfileImagePath { get; set; }

        // Navigation
        public virtual ICollection<CartItem> CartItems { get; set; } = new HashSet<CartItem>();
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
