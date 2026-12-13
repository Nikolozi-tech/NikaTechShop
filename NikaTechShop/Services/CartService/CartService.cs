
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Cart;
using NikaTechShop.Models;

namespace NikaTechShop.Services.CartService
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
                .Include(c => c.Items)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return new CartResponse();
            }

            return new CartResponse
            {
                CartId = cart.Id,

                Items = cart.Items.Select(ci => new CartItemResponse
                {
                    ProductId = ci.ProductId,
                    ProductName = ci.Product.Name,
                    Price = ci.Product.Price,
                    Quantity = ci.Quantity,
                    TotalPrice = ci.Product.Price * ci.Quantity
                }).ToList(),

                TotalAmount = cart.Items.Sum(ci => ci.Product.Price * ci.Quantity)
            };
        }

        public async Task<bool> AddToCartAsync(int userId, AddToCartRequest request)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == request.ProductId);

            if (product == null)
            {
                return false;
            }

            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            var cartItem = cart.Items
                .FirstOrDefault(ci => ci.ProductId == request.ProductId);

            int newQuantity = (cartItem?.Quantity ?? 0) + request.Quantity;

            if (newQuantity > product.StockQuantity)
            {
                return false;
            }

            if (cartItem != null)
            {
                cartItem.Quantity = newQuantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = product.Id,
                    Quantity = request.Quantity
                };

                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateCartItemAsync(int userId, int productId, int quantity)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci =>
                    ci.Cart.UserId == userId &&
                    ci.ProductId == productId);

            if (cartItem == null)
            {
                return false;
            }

            if (quantity < 1 || quantity > cartItem.Product.StockQuantity)
            {
                return false;
            }

            cartItem.Quantity = quantity;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveCartItemAsync(int userId, int productId)
        {
            var cartItem = await _context.CartItems
                .Include(ci => ci.Cart)
                .FirstOrDefaultAsync(ci =>
                    ci.Cart.UserId == userId &&
                    ci.ProductId == productId);

            if (cartItem == null)
            {
                return false;
            }

            _context.CartItems.Remove(cartItem);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
