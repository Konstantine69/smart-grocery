using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartGrocery.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace SmartGrocery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly SmartGroceryDbContext _context;

        public TestController(SmartGroceryDbContext context)
        {
            _context = context;
        }

        [HttpGet("db")]
        public async Task<IActionResult> TestDb()
        {
            try
            {
                var count = await _context.Products.CountAsync();
                return Ok(new { message = "DB connection OK", productCount = count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "DB connection failed", error = ex.Message });
            }
        }

        [HttpPost("simple-product")]
        [Authorize]
        public async Task<IActionResult> CreateSimpleProduct()
        {
            try
            {
                var product = new Product
                {
                    Name = "Simple Test",
                    Description = "Simple test product",
                    Price = 9.99m,
                    StockQuantity = 10,
                    CategoryId = 1,
                    UnitValue = 1.0m,
                    Unit = Models.Enums.UnitType.Pcs,
                    CreatedAt = DateTime.Now
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Product created successfully", productId = product.Id });
            }
            catch (Exception ex)
            {
                var innerEx = ex.InnerException?.Message ?? "No inner exception";
                return BadRequest(new { 
                    message = "Failed to create product", 
                    error = ex.Message,
                    innerError = innerEx,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpPost("minimal-product")]
        [Authorize]
        public async Task<IActionResult> CreateMinimalProduct()
        {
            try
            {
                // Попробуем создать продукт с минимальными полями
                var product = new Product
                {
                    Name = "Minimal Test",
                    Price = 5.00m,
                    StockQuantity = 5,
                    CategoryId = 1,
                    UnitValue = 1.0m,
                    Unit = Models.Enums.UnitType.Pcs,
                    CreatedAt = DateTime.Now
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Minimal product created successfully", productId = product.Id });
            }
            catch (Exception ex)
            {
                var innerEx = ex.InnerException?.Message ?? "No inner exception";
                return BadRequest(new { 
                    message = "Failed to create minimal product", 
                    error = ex.Message,
                    innerError = innerEx
                });
            }
        }
    }
}
