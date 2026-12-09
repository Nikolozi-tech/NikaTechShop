using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO
{
    public class UpdateProductRequest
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
        [Range (1, int.MaxValue)]
        public int CategoryId { get; set; } 
    }
}
