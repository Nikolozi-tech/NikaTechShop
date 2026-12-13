using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Cart
{
    public class AddToCartRequest
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
