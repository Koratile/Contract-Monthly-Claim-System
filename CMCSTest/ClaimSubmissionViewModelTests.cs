using Contract_Monthly_Claim_System.Models.ViewModel;
using System.ComponentModel.DataAnnotations;
using Xunit;

public class ClaimSubmissionViewModelTests
{
    [Fact]
    public void ViewModel_ValidatesRequiredFields()
    {
        var model = new ClaimSubmissionViewModel
        {
            MonthYear = DateTime.Now,
            HoursWorked = 8,
            HourlyRate = 250
        };

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, context, results, true);

        Assert.True(isValid);
    }

    [Fact]
    public void ViewModel_MissingFields_FailsValidation()
    {
        var model = new ClaimSubmissionViewModel(); // Missing required fields

        var context = new ValidationContext(model);
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, context, results, true);

        Assert.False(isValid);
        Assert.NotEmpty(results);
    }
}
