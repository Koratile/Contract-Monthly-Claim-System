using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claim_System.Models
{
    /// <summary>
    /// Claim model used by repository and views.
    /// Added LecturerName for demo (since there's no identity system yet).
    /// </summary>
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string LecturerName { get; set; } = string.Empty;

        [Required]
        public DateTime MonthYear { get; set; }

        [Required]
        [Range(1, 500, ErrorMessage = "Hours must be between 1 and 500")]
        public decimal Hours { get; set; }

        [Required]
        public decimal Rate { get; set; } = 250m;

        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
        public DateTime SubmitDate { get; set; } = DateTime.Now;
        public DateTime? ApprovedDate { get; set; }



        [StringLength(500)]
        public string? AdditionalNotes { get; set; }

        // Navigation properties
        public List<Document> Documents { get; set; } = new List<Document>();
        public List<Approval> Approvals { get; set; } = new List<Approval>();

        public decimal TotalAmount => Hours * Rate;
    }

    public enum ClaimStatus
    {
        Submitted,
        Pending,
        Approved,
        Rejected
    }
}
