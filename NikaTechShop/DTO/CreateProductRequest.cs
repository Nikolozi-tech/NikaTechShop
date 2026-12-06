using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO
{
    public class CreateProductRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        [Range(0.01, 10000, ErrorMessage = "Price must be a positive value.")]
        public decimal Price { get; set; }
        [Range(0, 1000, ErrorMessage = "Stock quantity must be a non-negative value.")]
        public int StockQuantity { get; set; }
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;
    }
}
