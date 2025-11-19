using System.ComponentModel.DataAnnotations;
using Contract_Monthly_Claim_System.Models;

namespace Contract_Monthly_Claim_System.Models.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public RoleType Role { get; set; }
    }
}
