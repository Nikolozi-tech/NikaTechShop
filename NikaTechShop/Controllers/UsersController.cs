using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Users;
using NikaTechShop.Extensions;
using NikaTechShop.Models;
using NikaTechShop.Services.Users;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Roles.Admin)]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetAllAsync();

            return Ok(ApiResponse<IReadOnlyList<UserResponse>>.SuccessResponse(
                users,
                "Users retrieved successfully."));
        }

        [HttpPut("{id:int}/role")]
        public async Task<IActionResult> UpdateUserRole(int id, UpdateRoleRequest request)
        {
            var user = await _userService.UpdateRoleAsync(id, request.Role, User.GetUserId());

            return Ok(ApiResponse<UserResponse>.SuccessResponse(
                user,
                "User role updated successfully."));
        }
    }
}
