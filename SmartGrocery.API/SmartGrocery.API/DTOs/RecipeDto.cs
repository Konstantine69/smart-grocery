namespace SmartGrocery.API.DTOs
{
    public class AiRecipeResponseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public string Instructions { get; set; } = string.Empty;
    }

    public class RecipeRequestDto
    {
        public List<string> Ingredients { get; set; } = new();
    }
}
