using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Cart
{
    public class UpdateCartItemRequest
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
