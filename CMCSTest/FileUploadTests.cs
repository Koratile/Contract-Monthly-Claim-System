using Contract_Monthly_Claim_System.Models.ViewModel;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace ContractMonthlyClaimSystem.Tests
{
    public class FileUploadTests
    {
        [Fact]
        public void ClaimSubmissionViewModel_ValidData_PassesValidation()
        {
            // Arrange
            var model = new ClaimSubmissionViewModel
            {
                MonthYear = new DateTime(2024, 3, 1),
                HoursWorked = 40,
                HourlyRate = 250
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(model, context, results, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(results);
        }

        [Fact]
        public void ClaimSubmissionViewModel_InvalidHours_FailsValidation()
        {
            // Arrange
            var model = new ClaimSubmissionViewModel
            {
                MonthYear = new DateTime(2024, 3, 1),
                HoursWorked = 0, // Invalid - below minimum
                HourlyRate = 250
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(model, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains("HoursWorked"));
        }

        [Theory]
        [InlineData(1, 250, 250)]
        [InlineData(40, 250, 10000)]
        [InlineData(100, 300, 30000)]
        public void TotalAmount_Calculation_Correct(decimal hours, decimal rate, decimal expected)
        {
            // Arrange
            var model = new ClaimSubmissionViewModel
            {
                HoursWorked = hours,
                HourlyRate = rate
            };

            // Act & Assert
            Assert.Equal(expected, model.TotalAmount);
        }

        [Fact]
        public void ClaimSubmissionViewModel_AdditionalNotes_TooLong_FailsValidation()
        {
            // Arrange
            var model = new ClaimSubmissionViewModel
            {
                MonthYear = new DateTime(2024, 3, 1),
                HoursWorked = 40,
                HourlyRate = 250,
                AdditionalNotes = new string('A', 501) // 501 characters - too long
            };

            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(model, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains("AdditionalNotes"));
        }
    }
}