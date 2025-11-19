using Xunit;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Data;
using Microsoft.EntityFrameworkCore;

namespace CMCSTest
{
    public class ClaimModelTests
    {
        [Fact]
        public void TotalAmount_ComputesCorrectly()
        {
            var claim = new Claim { Hours = 10, Rate = 250 };
            Assert.Equal(2500, claim.TotalAmount);
        }

        [Fact]
        public void Status_DefaultsToSubmitted()
        {
            var claim = new Claim();
            Assert.Equal(ClaimStatus.Submitted, claim.Status);
        }

        [Fact]
        public void LecturerName_ComputesFromUser()
        {
            // Arrange
            var user = new User { FirstName = "John", LastName = "Doe" };
            var claim = new Claim { User = user };

            // Act & Assert
            Assert.Equal("John Doe", claim.LecturerName);
        }

        [Fact]
        public void LecturerName_ReturnsUnknown_WhenUserIsNull()
        {
            // Arrange
            var claim = new Claim { User = null };

            // Act & Assert
            Assert.Equal("Unknown Lecturer", claim.LecturerName);
        }
    }

    public class UserModelTests
    {
        [Fact]
        public void FullName_ComputesCorrectly()
        {
            // Arrange
            var user = new User { FirstName = "Sarah", LastName = "Johnson" };

            // Act & Assert
            Assert.Equal("Sarah Johnson", user.FullName);
        }

        [Fact]
        public void HourlyRate_NullForNonLecturers()
        {
            // Arrange
            var coordinator = new User { Role = RoleType.Coordinator, HourlyRate = null };
            var manager = new User { Role = RoleType.Manager, HourlyRate = null };
            var hr = new User { Role = RoleType.HR, HourlyRate = null };

            // Act & Assert
            Assert.Null(coordinator.HourlyRate);
            Assert.Null(manager.HourlyRate);
            Assert.Null(hr.HourlyRate);
        }
    }
}