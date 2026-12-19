using NikaTechShop.DTO.Carts;

namespace NikaTechShop.Services.Carts
{
    // Every change returns the updated cart, so the client does not need a second request.
    public interface ICartService
    {
        Task<CartResponse> GetCartAsync(int userId);

        Task<CartResponse> AddToCartAsync(int userId, AddToCartRequest request);

        Task<CartResponse> UpdateCartItemAsync(int userId, int productId, int quantity);

        Task<CartResponse> RemoveCartItemAsync(int userId, int productId);
    }
}
