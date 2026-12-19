using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Carts;
using NikaTechShop.Exceptions;
using NikaTechShop.Models;

namespace NikaTechShop.Services.Carts
{
    public class CartService : ICartService
    {
        private readonly NikaTechShopDbContext _context;

        public CartService(NikaTechShopDbContext context)
        {
            _context = context;
        }

        public async Task<CartResponse> GetCartAsync(int userId)
        {
            var cart = await _context.Carts
                .AsNoTracking()
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            return cart == null ? new CartResponse() : MapToResponse(cart);
        }

        public async Task<CartResponse> AddToCartAsync(int userId, AddToCartRequest request)
        {
            var product = await _context.Products.FindAsync(request.ProductId)
                ?? throw new NotFoundException($"Product with ID {request.ProductId} was not found.");

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
            }

            var cartItem = cart.Items
                .FirstOrDefault(ci => ci.ProductId == request.ProductId);

            var newQuantity = (cartItem?.Quantity ?? 0) + request.Quantity;

            EnsureEnoughStock(product, newQuantity);

            if (cartItem != null)
            {
                cartItem.Quantity = newQuantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    Quantity = request.Quantity
                });
            }

            // One SaveChanges stores a new cart and its first item together.
            await _context.SaveChangesAsync();

            return await GetCartAsync(userId);
        }

        public async Task<CartResponse> UpdateCartItemAsync(int userId, int productId, int quantity)
        {
            if (quantity < 1)
            {
                throw new BadRequestException("Quantity must be at least 1.");
            }

            var cartItem = await FindCartItemAsync(userId, productId);

            EnsureEnoughStock(cartItem.Product, quantity);

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();

            return await GetCartAsync(userId);
        }

        public async Task<CartResponse> RemoveCartItemAsync(int userId, int productId)
        {
            var cartItem = await FindCartItemAsync(userId, productId);

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return await GetCartAsync(userId);
        }

        private async Task<CartItem> FindCartItemAsync(int userId, int productId)
        {
            return await _context.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci =>
                    ci.Cart.UserId == userId &&
                    ci.ProductId == productId)
                ?? throw new NotFoundException($"Product with ID {productId} is not in your cart.");
        }

        private static void EnsureEnoughStock(Product product, int quantity)
        {
            if (quantity > product.StockQuantity)
            {
                throw new BadRequestException(
                    $"Only {product.StockQuantity} item(s) of {product.Name} are in stock.");
            }
        }

        private static CartResponse MapToResponse(Cart cart)
        {
            return new CartResponse
            {
                CartId = cart.Id,

                Items = cart.Items.Select(ci => new CartItemResponse
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    Price = ci.Product.Price,
                    Quantity = ci.Quantity,
                    TotalPrice = ci.GetLineTotal()
                }).ToList(),

                TotalAmount = cart.GetTotalAmount()
            };
        }
    }
}
