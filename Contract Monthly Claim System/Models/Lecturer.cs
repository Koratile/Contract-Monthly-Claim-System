namespace Contract_Monthly_Claim_System.Models
{
    public class Lecturer
    {
        public int Id { get; set; }

        // Mark as required to satisfy compiler and enforce presence
        public required string Name { get; set; }

        public decimal HourlyRate { get; set; }

        // Initialize collection to avoid null warning
        public ICollection<Claim> Claims { get; set; } = new List<Claim>();
    }
}
