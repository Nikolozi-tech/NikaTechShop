using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO
{
    public class CreateCategoryRequest
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
