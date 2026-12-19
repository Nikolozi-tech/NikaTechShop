using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Products
{
    // IValidatableObject: the check across two fields runs with the normal
    // model validation, so no endpoint has to repeat it.
    public class ProductQueryParameters : IValidatableObject
    {
        [StringLength(100)]
        public string? Search { get; set; }

        public int? CategoryId { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? MaxPrice { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MinPrice.HasValue && MaxPrice.HasValue && MinPrice > MaxPrice)
            {
                yield return new ValidationResult(
                    "MinPrice cannot be greater than MaxPrice.",
                    [nameof(MinPrice), nameof(MaxPrice)]);
            }
        }
    }
}
