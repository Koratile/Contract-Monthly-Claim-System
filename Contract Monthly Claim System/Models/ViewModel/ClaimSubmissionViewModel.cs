using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claim_System.Models.ViewModel
{
    public class ClaimSubmissionViewModel
    {
        [Required(ErrorMessage = "Please select the month and year for this claim")]
        [Display(Name = "Claim Period")]
        [DataType(DataType.Date)]
        public DateTime MonthYear { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [Required(ErrorMessage = "Please enter the number of hours worked")]
        [Range(1, 500, ErrorMessage = "Hours must be between 1 and 500")]
        [Display(Name = "Total Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; } = 250;

        public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
        public DateTime SubmitDate { get; set; } = DateTime.Now;

        [Display(Name = "Additional Notes (Optional)")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string? AdditionalNotes { get; set; }

        [Display(Name = "Total Claim Amount")]
        public decimal TotalAmount => HoursWorked * HourlyRate;

        [Display(Name = "Supporting Documents")]
        public List<IFormFile>? Documents { get; set; }

        [Display(Name = "Accepted File Types: PDF, Word, Excel (max 5MB)")]
        public string AcceptedFileTypes  => "PDF, Word, Excel (Max 5MB each)";
    }
}
