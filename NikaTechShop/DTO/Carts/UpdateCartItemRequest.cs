using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Carts
{
    public class UpdateCartItemRequest
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
