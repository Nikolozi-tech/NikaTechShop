
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Cart;
using NikaTechShop.Services.CartService;
using System.Security.Claims;

namespace NikaTechShop.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = GetUserId();

            var cart = await _cartService.GetCartAsync(userId);

            return Ok(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(AddToCartRequest request)
        {
            var userId = GetUserId();

            var result = await _cartService.AddToCartAsync(userId, request);

            if (!result)
            {
                return BadRequest("Product does not exist or requested quantity exceeds available stock.");
            }

            return Ok("Product added to cart successfully.");
        }

        [HttpPut("{productId}")]
        public async Task<IActionResult> UpdateCartItem(int productId, UpdateCartItemRequest request)
        {
            var userId = GetUserId();

            var result = await _cartService.UpdateCartItemAsync(
                userId, productId, request.Quantity);

            if (!result)
            {
                return BadRequest("Cart item not found or invalid quantity.");
            }

            return Ok("Cart item updated successfully.");
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveCartItem(int productId)
        {
            var userId = GetUserId();

            var result = await _cartService.RemoveCartItemAsync(userId, productId);

            if (!result)
            {
                return NotFound("Cart item not found.");
            }

            return Ok("Cart item removed successfully.");
        }
    }
}
