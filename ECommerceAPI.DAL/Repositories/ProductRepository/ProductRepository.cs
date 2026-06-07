using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.DAL
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<(IEnumerable<Product> Products, int TotalCount)> GetFilteredAsync(int? categoryId, string? name, int pageNumber, int pageSize);
        Task<Product?> GetByIdWithCategoryAsync(int id);
    }

    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<(IEnumerable<Product> Products, int TotalCount)> GetFilteredAsync(int? categoryId, string? name, int pageNumber, int pageSize)
        {
            var query = _context.Products.Include(p => p.Category).AsNoTracking().AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.Name.Contains(name));

            var total = await query.CountAsync();
            var products = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (products, total);
        }

        public async Task<Product?> GetByIdWithCategoryAsync(int id)
            => await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }
}
