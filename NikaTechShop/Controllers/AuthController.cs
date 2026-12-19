using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NikaTechShop.DTO.Auth;
using NikaTechShop.DTO.Common;
using NikaTechShop.DTO.Users;
using NikaTechShop.Extensions;
using NikaTechShop.Services.Auth;
using NikaTechShop.Services.Users;

namespace NikaTechShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AuthController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                "User registered successfully."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                "Logged in successfully."));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
        {
            var result = await _authService.RefreshTokenAsync(request);

            return Ok(ApiResponse<AuthResponse>.SuccessResponse(
                result,
                "Token refreshed successfully."));
        }

        // Reads the user from the database, not from the token,
        // so a role change is visible here right away.
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var user = await _userService.GetByIdAsync(User.GetUserId());

            return Ok(ApiResponse<UserResponse>.SuccessResponse(
                user,
                "Current user retrieved successfully."));
        }
    }
}
