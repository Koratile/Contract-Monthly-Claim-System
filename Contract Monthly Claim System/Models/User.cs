namespace Contract_Monthly_Claim_System.Models
{
    public enum RoleType
    {
        Lecturer,
        Coordinator,
        Manager
    }
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public RoleType Role { get; set; }
    }
}
