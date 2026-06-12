using SmartGrocery.API.Models.Enums;

namespace SmartGrocery.API.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public decimal UnitValue { get; set; }
        public string? ImageUrl { get; set; }
        public UnitType Unit { get; set; } = UnitType.Pcs;
    }

    public class UpdateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public decimal UnitValue { get; set; }
        public string? ImageUrl { get; set; }
        public UnitType Unit { get; set; } = UnitType.Pcs;
    }
}
