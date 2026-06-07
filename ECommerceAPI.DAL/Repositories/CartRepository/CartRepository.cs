using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.DAL
{
    public interface ICartRepository : IGenericRepository<CartItem>
    {
        Task<IEnumerable<CartItem>> GetUserCartAsync(string userId);
        Task<CartItem?> GetCartItemAsync(string userId, int productId);
        void DeleteRange(IEnumerable<CartItem> items);
    }

    public class CartRepository : GenericRepository<CartItem>, ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context) { }

        // NO AsNoTracking here — we need EF to track these entities
        // so we can update product stock and delete cart items in the same transaction
        public async Task<IEnumerable<CartItem>> GetUserCartAsync(string userId)
            => await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

        public async Task<CartItem?> GetCartItemAsync(string userId, int productId)
            => await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        public void DeleteRange(IEnumerable<CartItem> items)
            => _context.CartItems.RemoveRange(items);
    }
}
