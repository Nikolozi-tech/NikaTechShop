
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NikaTechShop.Data;
using NikaTechShop.DTO.Users;
using NikaTechShop.Models;
using System.Security.Claims;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize(Roles = Roles.Admin)]
    public class UsersController : ControllerBase
    {
        private readonly NikaTechShopDbContext _context;

        public UsersController(NikaTechShopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Select(u => new
                {
                    u.Id,
                    u.FullName,
                    u.Email,
                    u.Role,
                    u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpPut("{id}/role")]
        public async Task<IActionResult> UpdateUserRole(
            int id,
            UpdateRoleRequest request)
        {
            if (!Roles.IsValid(request.Role))
                return BadRequest("Invalid role.");

            // stops an Admin from demoting themselves and leaving the shop without any Admin
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId == id.ToString())
                return BadRequest("You cannot change your own role.");

            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound("User not found.");

            user.Role = request.Role;

            await _context.SaveChangesAsync();

            return Ok("User role updated successfully.");
        }
    }
}
