
using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Auth
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;
    }
}
