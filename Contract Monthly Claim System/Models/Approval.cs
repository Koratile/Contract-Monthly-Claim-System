namespace Contract_Monthly_Claim_System.Models
{
    public class Approval
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public int ApproverId { get; set; }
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
