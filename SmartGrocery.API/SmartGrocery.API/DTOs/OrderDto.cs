using SmartGrocery.API.Models.Enums;

namespace SmartGrocery.API.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus? Status { get; set; }
        public string ShippingAddress { get; set; }
        public DateTime? CreatedAt { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}