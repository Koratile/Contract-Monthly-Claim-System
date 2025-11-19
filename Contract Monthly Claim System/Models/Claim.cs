using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claim_System.Models
{
    public class Claim
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        [Required]
        [Display(Name = "Month/Year")]
        [DataType(DataType.Date)]
        public DateTime MonthYear { get; set; }

        [Required]
        [Range(1, 180, ErrorMessage = "Hours must be between 1 and 180")]
        public decimal Hours { get; set; }

        public decimal Rate { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
        public DateTime SubmitDate { get; set; } = DateTime.Now;
        public DateTime? ApprovedDate { get; set; }

        [StringLength(500)]
        public string? AdditionalNotes { get; set; }

        public decimal TotalAmount => Hours * Rate;

        // Navigation properties
        public List<Document> Documents { get; set; } = new List<Document>();
        public List<Approval> Approvals { get; set; } = new List<Approval>();
    }

    public enum ClaimStatus
    {
        Submitted,
        Pending,
        Approved,
        Rejected,
        Processed
    }
}
