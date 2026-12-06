using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO
{
    public class ProductQueryParameters
    {
        public string? SearchItem { get; set; }
        public string? Category { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;
        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
    }
}
