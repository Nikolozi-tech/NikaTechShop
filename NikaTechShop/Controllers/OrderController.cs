
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Orders;
using NikaTechShop.Services.OrderService;
using System.Security.Claims;

namespace NikaTechShop.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetUserId()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.Parse(userIdValue!);
        }

       
        [HttpPost]
        public async Task<IActionResult> CreateOrder()
        {
            var userId = GetUserId();

            try
            {
                var order = await _orderService.CreateOrderAsync(userId);

                return CreatedAtAction(
                    nameof(GetOrderById),
                    new { id = order.OrderId },
                    order);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    
        [HttpGet("my")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = GetUserId();

            var orders = await _orderService.GetOrdersAsync(userId);

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = GetUserId();

            var order = await _orderService.GetOrderByIdAsync(
                id, userId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            return Ok(order);
        }
    }
}
