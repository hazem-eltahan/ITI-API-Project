namespace ECommerceAPI.DAL
{
    public class Category : IAuditEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
