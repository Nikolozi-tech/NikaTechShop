using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Carts;
using NikaTechShop.DTO.Common;
using NikaTechShop.Extensions;
using NikaTechShop.Services.Carts;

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

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _cartService.GetCartAsync(User.GetUserId());

            return Ok(ApiResponse<CartResponse>.SuccessResponse(
                cart,
                "Cart retrieved successfully."));
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(AddToCartRequest request)
        {
            var cart = await _cartService.AddToCartAsync(User.GetUserId(), request);

            return Ok(ApiResponse<CartResponse>.SuccessResponse(
                cart,
                "Product added to cart successfully."));
        }

        [HttpPut("{productId:int}")]
        public async Task<IActionResult> UpdateCartItem(int productId, UpdateCartItemRequest request)
        {
            var cart = await _cartService.UpdateCartItemAsync(
                User.GetUserId(), productId, request.Quantity);

            return Ok(ApiResponse<CartResponse>.SuccessResponse(
                cart,
                "Cart item updated successfully."));
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> RemoveCartItem(int productId)
        {
            var cart = await _cartService.RemoveCartItemAsync(User.GetUserId(), productId);

            return Ok(ApiResponse<CartResponse>.SuccessResponse(
                cart,
                "Cart item removed successfully."));
        }
    }
}
