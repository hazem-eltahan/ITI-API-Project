using ECommerceAPI.Common;
using ECommerceAPI.DAL;

namespace ECommerceAPI.BLL
{
    public interface IOrderManager
    {
        Task<GeneralResult<OrderReadDto>> PlaceOrderAsync(string userId, PlaceOrderDto dto);
        Task<GeneralResult<IEnumerable<OrderReadDto>>> GetOrderHistoryAsync(string userId);
        Task<GeneralResult<OrderReadDto>> GetOrderByIdAsync(string userId, int orderId);
    }

    public class OrderManager : IOrderManager
    {
        private readonly IUnitOfWork _uow;

        public OrderManager(IUnitOfWork uow)
        {
            _uow = uow;
        }

        private static OrderReadDto ToDto(Order o) => new()
        {
            Id = o.Id,
            TotalAmount = o.TotalAmount,
            Status = o.Status.ToString(),
            ShippingAddress = o.ShippingAddress,
            CreatedAt = o.CreatedAt,
            Items = o.OrderItems.Select(oi => new OrderItemReadDto
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name ?? string.Empty,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            })
        };

        public async Task<GeneralResult<OrderReadDto>> PlaceOrderAsync(string userId, PlaceOrderDto dto)
        {
            // Get cart items WITHOUT AsNoTracking so EF tracks them properly
            var cartItems = (await _uow.CartRepository.GetUserCartAsync(userId)).ToList();
            if (!cartItems.Any())
                return GeneralResult<OrderReadDto>.Fail("Your cart is empty.");

            // Validate stock and build order items using the product already loaded in cart
            var orderItems = new List<OrderItem>();
            decimal total = 0;

            foreach (var item in cartItems)
            {
                if (item.Product == null)
                    return GeneralResult<OrderReadDto>.Fail($"Product not found.");

                if (item.Product.Stock < item.Quantity)
                    return GeneralResult<OrderReadDto>.Fail($"Insufficient stock for '{item.Product.Name}'.");

                total += item.Product.Price * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                });
            }

            // Create the order
            var order = new Order
            {
                UserId = userId,
                TotalAmount = total,
                ShippingAddress = dto.ShippingAddress,
                Status = OrderStatus.Pending,
                OrderItems = orderItems
            };

            _uow.OrderRepository.Insert(order);

            // Deduct stock — use the product already tracked via cart items
            foreach (var item in cartItems)
            {
                item.Product.Stock -= item.Quantity;
                _uow.ProductRepository.Update(item.Product);
            }

            // Clear cart
            _uow.CartRepository.DeleteRange(cartItems);

            // Save everything in one transaction
            await _uow.SaveChangesAsync();

            // Re-fetch with full details
            var saved = await _uow.OrderRepository.GetOrderWithItemsAsync(order.Id, userId);
            return GeneralResult<OrderReadDto>.SuccessResult(ToDto(saved!), "Order placed successfully.");
        }

        public async Task<GeneralResult<IEnumerable<OrderReadDto>>> GetOrderHistoryAsync(string userId)
        {
            var orders = await _uow.OrderRepository.GetUserOrdersAsync(userId);
            return GeneralResult<IEnumerable<OrderReadDto>>.SuccessResult(orders.Select(ToDto));
        }

        public async Task<GeneralResult<OrderReadDto>> GetOrderByIdAsync(string userId, int orderId)
        {
            var order = await _uow.OrderRepository.GetOrderWithItemsAsync(orderId, userId);
            if (order == null) return GeneralResult<OrderReadDto>.NotFound();
            return GeneralResult<OrderReadDto>.SuccessResult(ToDto(order));
        }
    }
}
