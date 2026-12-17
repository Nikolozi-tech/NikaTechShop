
using System.ComponentModel.DataAnnotations;

namespace NikaTechShop.DTO.Users
{
    public class UpdateRoleRequest
    {
        [Required]
        [RegularExpression("^(Admin|Customer)$",
            ErrorMessage = "Role must be Admin or Customer.")]
        public string Role { get; set; } = string.Empty;
    }
}
