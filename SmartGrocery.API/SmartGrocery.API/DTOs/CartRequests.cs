namespace SmartGrocery.API.DTOs
{
    // DTO для добавления товара в корзину
    public class AddToCartDto
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1; // По умолчанию добавляем 1 шт.
    }

    // DTO для изменения количества (плюс/минус в корзине)
    public class UpdateCartItemDto
    {
        public int Quantity { get; set; }
    }
}