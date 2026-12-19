using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Categories
{
    public class CategoryRequest
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}
