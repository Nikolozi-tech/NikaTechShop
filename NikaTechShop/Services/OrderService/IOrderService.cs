
using NikaTechShop.DTO.Orders;

namespace NikaTechShop.Services.OrderService
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(int userId);

        Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(int userId);

        Task<OrderResponse?> GetOrderByIdAsync(int orderId, int userId);
    }
}
