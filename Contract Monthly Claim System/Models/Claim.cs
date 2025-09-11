namespace Contract_Monthly_Claim_System.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime MonthYear { get; set; }
        public decimal Hours { get; set; }
        public decimal Rate { get; set; } = 250; // Default hourly rate
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
        public DateTime SubmitDate { get; set; } = DateTime.Now;
    }

    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
