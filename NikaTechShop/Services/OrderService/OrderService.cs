
using System.Data;
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Orders;
using NikaTechShop.Models;

namespace NikaTechShop.Services.OrderService
{
    public class OrderService : IOrderService
    {
        private readonly NikaTechShopDbContext _context;
        private readonly ILogger<OrderService> _logger;
        public OrderService(NikaTechShopDbContext context, ILogger<OrderService> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<OrderResponse> CreateOrderAsync(int userId)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                _logger.LogInformation(
                    "Order creation started by UserId: {UserId}",
                    userId);

                var cart = await _context.Carts
                    .Include(c => c.Items)
                    .ThenInclude(ci => ci.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                if (cart == null || !cart.Items.Any())
                {
                    throw new InvalidOperationException(
                        "Cannot create an order with an empty cart.");
                }

                foreach (var item in cart.Items)
                {
                    if (item.Product == null)
                    {
                        throw new InvalidOperationException(
                            "A product in the cart no longer exists.");
                    }

                    if (item.Quantity > item.Product.StockQuantity)
                    {
                        throw new InvalidOperationException(
                            $"Not enough stock for {item.Product.Name}.");
                    }
                }

                decimal totalAmount = cart.Items.Sum(
                    item => item.Product.Price * item.Quantity);

                var order = new Order
                {
                    UserId = userId,
                    TotalAmount = totalAmount,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                foreach (var item in cart.Items)
                {
                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        UnitPrice = item.Product.Price,
                        Quantity = item.Quantity
                    };

                    order.Items.Add(orderItem);

                    item.Product.StockQuantity -= item.Quantity;
                }

                _context.Orders.Add(order);

                _context.CartItems.RemoveRange(cart.Items);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Order {OrderId} successfully created by UserId: {UserId}. " +
                    "TotalAmount: {TotalAmount}, ItemCount: {ItemCount}",
                    order.Id,
                    userId,
                    order.TotalAmount,
                    order.Items.Count);

                return MapToResponse(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Order creation failed. UserId: {UserId}. " +
                    "ErrorType: {ErrorType}. Reason: {Reason}",
                    userId,
                    ex.GetType().Name,
                    ex.Message);

                try
                {
                    await transaction.RollbackAsync();
                }
                catch (Exception rollbackException)
                {
                    _logger.LogError(
                        rollbackException,
                        "Transaction rollback failed for UserId: {UserId}",
                        userId);
                }

                throw;
            }
        }

        public async Task<IReadOnlyList<OrderResponse>> GetOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(MapToResponse).ToList();
        }

      
        public async Task<OrderResponse?> GetOrderByIdAsync(
            int orderId, int userId)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId &&
                    o.UserId == userId);

            if (order == null)
            {
                return null;
            }

            return MapToResponse(order);
        }


        private OrderResponse MapToResponse(Order order)
        {
            return new OrderResponse
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,

                Items = order.Items.Select(item => new OrderItemResponse
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    TotalPrice = item.UnitPrice * item.Quantity
                }).ToList()
            };
        }
    }
}
