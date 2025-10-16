namespace Contract_Monthly_Claim_System.Models
{
    /// <summary>
    /// Claim model used by repository and views.
    /// Added LecturerName for demo (since there's no identity system yet).
    /// </summary>
    public class Claim
    {
        public int Id { get; set; }
        public string LecturerName { get; set; } = string.Empty;
        public DateTime MonthYear { get; set; }
        public decimal Hours { get; set; }
        public decimal Rate { get; set; } = 250m;
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
        public DateTime SubmitDate { get; set; } = DateTime.Now;
        public string? AdditionalNotes { get; set; }

        // Navigation properties
        public List<Document> Documents { get; set; } = new List<Document>();
        public List<Approval> Approvals { get; set; } = new List<Approval>();
    }

    public enum ClaimStatus
    {
        Submitted,
        Pending,
        Approved,
        Rejected
    }
}
