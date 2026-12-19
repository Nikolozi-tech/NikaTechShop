using System.ComponentModel.DataAnnotations;
using NikaTechShop.Models;

namespace NikaTechShop.DTO.Users
{
    public class UpdateRoleRequest
    {
        // Built from the Roles constants, so a new role is added in one place only.
        [Required]
        [RegularExpression(
            "^(" + Roles.Admin + "|" + Roles.Customer + ")$",
            ErrorMessage = "Role must be " + Roles.Admin + " or " + Roles.Customer + ".")]
        public string Role { get; set; } = string.Empty;
    }
}
