namespace SmartGrocery.API.DTOs
{
    public class CartItemDto
    {
        public int Id { get; set; } // ID записи в таблице cart_items
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? ImageUrl { get; set; }
    }
}