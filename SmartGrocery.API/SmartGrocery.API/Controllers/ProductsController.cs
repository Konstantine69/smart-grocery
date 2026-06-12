using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartGrocery.API.Models;
using SmartGrocery.API.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace SmartGrocery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly SmartGroceryDbContext _context;

        public ProductsController(SmartGroceryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto productDto)
        {
            if (productDto == null)
            {
                return BadRequest("Product data is required");
            }

            if (string.IsNullOrEmpty(productDto.Name) || productDto.Price <= 0 || productDto.StockQuantity < 0)
            {
                return BadRequest("Invalid product data");
            }

            // Проверяем существование категории
            var category = await _context.Categories.FindAsync(productDto.CategoryId);
            if (category == null)
            {
                return BadRequest("Invalid category");
            }

            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                StockQuantity = productDto.StockQuantity,
                CategoryId = productDto.CategoryId,
                UnitValue = productDto.UnitValue,
                ImageUrl = productDto.ImageUrl,
                Unit = Models.Enums.UnitType.Pcs, // Явно устанавливаем значение enum
                CreatedAt = DateTime.Now
            };
            
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Возвращаем созданный продукт без загрузки категории
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto productDto)
        {
            if (productDto == null)
            {
                return BadRequest("Product data is required");
            }

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(productDto.Name) || productDto.Price <= 0 || productDto.StockQuantity < 0)
            {
                return BadRequest("Invalid product data");
            }

            // Проверяем существование категории
            var category = await _context.Categories.FindAsync(productDto.CategoryId);
            if (category == null)
            {
                return BadRequest("Invalid category");
            }

            // Обновляем поля
            existingProduct.Name = productDto.Name;
            existingProduct.Description = productDto.Description;
            existingProduct.Price = productDto.Price;
            existingProduct.StockQuantity = productDto.StockQuantity;
            existingProduct.CategoryId = productDto.CategoryId;
            existingProduct.UnitValue = productDto.UnitValue;
            existingProduct.ImageUrl = productDto.ImageUrl;
            existingProduct.Unit = productDto.Unit; // Устанавливаем Unit из DTO

            await _context.SaveChangesAsync();

            // Загружаем обновленный продукт с категорией для ответа
            var updatedProduct = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            return Ok(updatedProduct);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Проверяем, есть ли товар в корзинах или заказах
            var hasCartItems = await _context.CartItems.AnyAsync(ci => ci.ProductId == id);
            var hasOrderItems = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);

            if (hasCartItems || hasOrderItems)
            {
                return BadRequest("Cannot delete product that is in cart or orders");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}