using ECommerceAPI.DAL;

namespace ECommerceAPI.BLL
{
    public class PlaceOrderDto
    {
        public string? ShippingAddress { get; set; }
    }

    public class OrderItemReadDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class OrderReadDto
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ShippingAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<OrderItemReadDto> Items { get; set; } = new List<OrderItemReadDto>();
    }
}
