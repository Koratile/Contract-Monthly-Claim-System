using System.ComponentModel.DataAnnotations;

namespace Contract_Monthly_Claim_System.Models.ViewModel
{
    public class ClaimSubmissionViewModel
    {
        [Required]
        [Display(Name = "Month and Year")]
        public DateTime MonthYear { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [Required]
        [Range(1, 200, ErrorMessage = "Hours must be between 1 and 200")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; } = 250;

        [Display(Name = "Total Amount")]
        public decimal TotalAmount => HoursWorked * HourlyRate;

        public List<IFormFile>? Documents { get; set; }
    }
}
