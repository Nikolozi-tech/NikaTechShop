using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Orders;
using NikaTechShop.Exceptions;
using NikaTechShop.Models;

namespace NikaTechShop.Services.Orders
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
            _logger.LogInformation(
                "Order creation started by UserId: {UserId}",
                userId);

            // If anything throws before CommitAsync, disposing the transaction
            // (end of this method) rolls every change back. No catch block is needed,
            // and GlobalExceptionMiddleware logs the error once.
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || cart.Items.Count == 0)
            {
                throw new BadRequestException("Cannot create an order with an empty cart.");
            }

            foreach (var item in cart.Items)
            {
                if (item.Quantity > item.Product.StockQuantity)
                {
                    throw new BadRequestException(
                        $"Not enough stock for {item.Product.Name}. " +
                        $"Available: {item.Product.StockQuantity}.");
                }
            }

            var order = new Order
            {
                UserId = userId,
                TotalAmount = cart.GetTotalAmount(),
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in cart.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    UnitPrice = item.Product.Price,
                    Quantity = item.Quantity
                });

                // StockQuantity is a concurrency token (see ProductConfiguration).
                // If another order changed it after we read it, SaveChanges throws
                // and the middleware answers 409 instead of selling stock twice.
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

        public async Task<OrderResponse> GetOrderByIdAsync(int orderId, int userId)
        {
            // Filtering by UserId too: a user can never read someone else's order.
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId &&
                    o.UserId == userId)
                ?? throw new NotFoundException($"Order with ID {orderId} was not found.");

            return MapToResponse(order);
        }

        private static OrderResponse MapToResponse(Order order)
        {
            return new OrderResponse
            {
                OrderId = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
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
