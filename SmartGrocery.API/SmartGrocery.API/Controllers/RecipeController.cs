using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartGrocery.API.DTOs;
using SmartGrocery.API.Models;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;

namespace SmartGrocery.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RecipeController : ControllerBase
    {
        private readonly SmartGroceryDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public RecipeController(SmartGroceryDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("generate/{userId}")]
        public async Task<IActionResult> GenerateRecipe(int userId)
        {
            // 1. Достаем продукты из корзины пользователя
            var ingredients = await _context.CartItems
                .Where(ci => ci.UserId == userId)
                .Select(ci => ci.Product.Name)
                .ToListAsync();

            if (ingredients.Count == 0)
                return BadRequest(new { message = "Your cart is empty. Add some products first!" });

            // 2. Готовим запрос к Python ИИ-сервису
            var httpClient = _httpClientFactory.CreateClient();
            var payload = new { ingredients = ingredients };

            // ВАЖНО: убедись, что адрес совпадает с портом uvicorn (обычно 8000)
            var pythonServiceUrl = "http://127.0.0.1:8000/generate-recipe";

            try
            {
                var response = await httpClient.PostAsJsonAsync(pythonServiceUrl, payload);

                if (!response.IsSuccessStatusCode)
                    return StatusCode(500, new { message = "AI service is temporarily unavailable" });

                // 3. Получаем ответ от Python
                var aiData = await response.Content.ReadFromJsonAsync<AiRecipeResponseDto>();

                if (aiData == null) return StatusCode(500, new { message = "Error processing recipe" });

                Console.WriteLine($"AI returned title: {aiData.Title}");

                // 4. Сохраняем рецепт в базу данных (таблица saved_recipes)
                var savedRecipe = new SavedRecipe
                {
                    UserId = userId,
                    Title = aiData.Title,
                    Ingredients = aiData.Ingredients,
                    Instructions = aiData.Instructions,
                };

                _context.SavedRecipes.Add(savedRecipe);
                await _context.SaveChangesAsync();

                // 5. Возвращаем результат
                return Ok(new
                {
                    message = "Recipe successfully generated and saved!",
                    recipe = aiData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"AI service communication error: {ex.Message}" });
            }
        }
    }
}