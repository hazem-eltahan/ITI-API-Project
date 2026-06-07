namespace ECommerceAPI.BLL
{
    public class AddToCartDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CartItemReadDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
        public string? ProductImagePath { get; set; }
    }

    public class CartReadDto
    {
        public IEnumerable<CartItemReadDto> Items { get; set; } = new List<CartItemReadDto>();
        public decimal GrandTotal => Items.Sum(i => i.TotalPrice);
    }
}
