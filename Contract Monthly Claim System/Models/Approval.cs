namespace Contract_Monthly_Claim_System.Models
{
    public class Approval
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        // Navigation property back to Claim
        public Claim Claim { get; set; } = null!;
        public int ApproverId { get; set; }
        public User Approver { get; set; } = null!; // This property was missing!
        public ApprovalDecision Decision { get; set; }
        public string Comments { get; set; } = string.Empty;
        public DateTime DecisionDate { get; set; } = DateTime.Now;

    }

    public enum ApprovalDecision
    {
        Approved,
        Rejected
    }
}
