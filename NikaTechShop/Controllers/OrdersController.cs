using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Orders;
using NikaTechShop.Extensions;
using NikaTechShop.Services.Orders;

namespace NikaTechShop.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder()
        {
            var order = await _orderService.CreateOrderAsync(User.GetUserId());

            return CreatedAtAction(
                nameof(GetOrderById),
                new { id = order.OrderId },
                ApiResponse<OrderResponse>.SuccessResponse(
                    order,
                    "Order created successfully."));
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _orderService.GetOrdersAsync(User.GetUserId());

            return Ok(ApiResponse<IReadOnlyList<OrderResponse>>.SuccessResponse(
                orders,
                "Orders retrieved successfully."));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id, User.GetUserId());

            return Ok(ApiResponse<OrderResponse>.SuccessResponse(
                order,
                "Order retrieved successfully."));
        }
    }
}
