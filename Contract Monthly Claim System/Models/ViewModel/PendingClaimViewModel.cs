namespace Contract_Monthly_Claim_System.Models.ViewModel
{
    public class PendingClaimViewModel
    {
        public int ClaimId { get; set; }
        public string LecturerName { get; set; } = string.Empty;
        public DateTime MonthYear { get; set; }
        public decimal Hours { get; set; }
        public decimal Rate { get; set; }
        public decimal TotalAmount => Hours * Rate;
        public DateTime SubmitDate { get; set; }
        public string? AdditionalNotes { get; set; }
        public bool HasDocuments { get; set; }
        public int DocumentCount { get; set; }
        public ClaimStatus Status { get; set; }
    }
}
