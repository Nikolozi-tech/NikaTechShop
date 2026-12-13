
using NikaTechShop.DTO.Cart;

namespace NikaTechShop.Services.CartService
{
    public interface ICartService
    {
        Task<CartResponse> GetCartAsync(int userId);

        Task<bool> AddToCartAsync(int userId, AddToCartRequest request);

        Task<bool> UpdateCartItemAsync(int userId, int productId, int quantity);

        Task<bool> RemoveCartItemAsync(int userId, int productId);
    }
}
