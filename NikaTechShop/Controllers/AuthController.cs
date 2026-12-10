
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Auth;
using NikaTechShop.Services.AuthService;
using System.Security.Claims;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController (IAuthService authService)    
        {
            _authService = authService;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            if (result == null)
                return Conflict("User already Exists");

            return Ok(result);
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result == null)
                return Conflict("Invalid email or password");

            return Ok(result);
        }

        [Authorize]
        [HttpGet("me")]

        public IActionResult GetCurrentUser()
        {
            return Ok(new
            {
                Id = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Fullname = User.FindFirstValue(ClaimTypes.Name),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role)

            });
        }

    }
}
