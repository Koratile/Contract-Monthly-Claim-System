using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claim_System.Models.ViewModel
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public RoleType Role { get; set; }
    }

    public enum RoleType
    {
        Lecturer,
        Manager,
        Coordinator
    }
}
