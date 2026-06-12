using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartGrocery.API.DTOs;
using SmartGrocery.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace SmartGrocery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly SmartGroceryDbContext _context;

        public CartController(SmartGroceryDbContext context)
        {
            _context = context;
        }

        // 1. ДОБАВИТЬ В КОРЗИНУ (POST)
        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto request)
        {
            // Получаем информацию о продукте
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId);
            if (product == null) return NotFound("Product not found");

            // Проверяем, существует ли юзер (пока нет авторизации, передаем ID явно)
            var userExists = await _context.Users.AnyAsync(u => u.Id == request.UserId);
            if (!userExists) return NotFound(new { message = "User not found" });

            // Проверяем, достаточно ли товара на складе
            if (product.StockQuantity <= 0) return BadRequest(new { message = "Product is out of stock" });

            // Ищем, есть ли уже этот товар в корзине этого юзера
            var existingCartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == request.UserId && ci.ProductId == request.ProductId);

            if (existingCartItem != null)
            {
                // Если есть - проверяем, не превысит ли новое количество доступное на складе
                var newTotalQuantity = existingCartItem.Quantity + request.Quantity;
                if (newTotalQuantity > product.StockQuantity)
                {
                    return BadRequest(new { message = $"Not enough stock. Available: {product.StockQuantity} pcs, already in cart: {existingCartItem.Quantity} pcs." });
                }
                existingCartItem.Quantity = newTotalQuantity;
            }
            else
            {
                // Если нет - проверяем, достаточно ли товара на складе для запрашиваемого количества
                if (request.Quantity > product.StockQuantity)
                {
                    return BadRequest(new { message = $"Not enough stock. Available: {product.StockQuantity} pcs, requested: {request.Quantity} pcs." });
                }
                
                var newCartItem = new CartItem
                {
                    UserId = request.UserId,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity
                };
                _context.CartItems.Add(newCartItem);
            }

            // Сохраняем изменения в базу данных PostgreSQL
            await _context.SaveChangesAsync();

            return Ok("Товар успешно добавлен в корзину");
        }

        // 2. ИЗМЕНИТЬ КОЛИЧЕСТВО (PUT)
        [HttpPut("{cartItemId}")]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, [FromBody] UpdateCartItemDto request)
        {
            if (request.Quantity <= 0)
                return BadRequest("Количество должно быть больше нуля");

            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem == null) return NotFound("Запись в корзине не найдена");

            // Получаем информацию о продукте для проверки доступного количества
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == cartItem.ProductId);
            if (product == null) return NotFound("Продукт не найден");

            // Проверяем, не превышает ли запрашиваемое количество доступное на складе
            if (request.Quantity > product.StockQuantity)
            {
                return BadRequest(new { message = $"Not enough stock. Available: {product.StockQuantity} pcs, requested: {request.Quantity} pcs." });
            }

            cartItem.Quantity = request.Quantity;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Количество обновлено" });
        }

        // УДАЛИТЬ КОНКРЕТНЫЙ ПРОДУКТ ИЗ КОРЗИНЫ ЮЗЕРА
        [HttpDelete("remove-item")]
        public async Task<IActionResult> RemoveProductFromCart(int userId, int productId)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == productId);

            if (cartItem == null)
                return NotFound("Такой товар в корзине пользователя не найден");

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok("Товар удален из корзины");
        }

        // ДОПОЛНИТЕЛЬНО: ОЧИСТИТЬ ВСЮ КОРЗИНУ ЮЗЕРА
        [HttpDelete("clear/{userId}")]
        public async Task<IActionResult> ClearCart(int userId)
        {
            var items = _context.CartItems.Where(ci => ci.UserId == userId);
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return Ok("Корзина полностью очищена");
        }
    }
}