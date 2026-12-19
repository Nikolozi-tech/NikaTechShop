using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.Settings
{
    // Bound from the "Jwt" section of appsettings (Options pattern).
    // Program.cs validates it at startup, so a missing key fails fast.
    public class JwtSettings
    {
        public const string SectionName = "Jwt";

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        // HMAC-SHA256 needs a key of at least 256 bits (32 bytes).
        [Required]
        [MinLength(32)]
        public string Key { get; set; } = string.Empty;

        [Range(1, 1440)]
        public int AccessTokenMinutes { get; set; } = 120;

        [Range(1, 90)]
        public int RefreshTokenDays { get; set; } = 7;
    }
}
