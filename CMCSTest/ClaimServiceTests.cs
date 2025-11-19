using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContractMonthlyClaimSystem.Tests
{
    public class ClaimServiceTests
    {
        private ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task SubmitClaim_WithUserRelationship_CreatesClaimAsync()
        {
            // Arrange
            using var context = CreateContext();

            // Create a user first
            var user = new User
            {
                FirstName = "Dr. Test",
                LastName = "Lecturer",
                Email = "test@university.com",
                Role = RoleType.Lecturer,
                HourlyRate = 280.00m
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var claim = new Claim
            {
                UserId = user.Id,
                MonthYear = new DateTime(2024, 3, 1),
                Hours = 40,
                Rate = user.HourlyRate.Value, // Use user's hourly rate
                Status = ClaimStatus.Submitted,
                SubmitDate = DateTime.Now
            };

            // Act
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            // Assert
            var savedClaim = await context.Claims
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == user.Id);
            Assert.NotNull(savedClaim);
            Assert.Equal(40, savedClaim.Hours);
            Assert.Equal(280.00m, savedClaim.Rate);
            Assert.Equal(ClaimStatus.Submitted, savedClaim.Status);
            Assert.Equal(11200, savedClaim.TotalAmount);
            Assert.Equal("Dr. Test Lecturer", savedClaim.LecturerName);
        }

        [Fact]
        public async Task ApproveClaim_UpdatesStatusToApprovedAsync()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User { FirstName = "John", LastName = "Lecturer", Role = RoleType.Lecturer };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var claim = new Claim
            {
                UserId = user.Id,
                MonthYear = new DateTime(2024, 3, 1),
                Hours = 35,
                Rate = 250,
                Status = ClaimStatus.Pending
            };

            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            // Act
            claim.Status = ClaimStatus.Approved;
            claim.ApprovedDate = DateTime.Now;
            context.Claims.Update(claim);
            await context.SaveChangesAsync();

            // Assert
            var updatedClaim = await context.Claims.FindAsync(claim.Id);
            Assert.Equal(ClaimStatus.Approved, updatedClaim.Status);
            Assert.NotNull(updatedClaim.ApprovedDate);
        }

        [Fact]
        public async Task RejectClaim_UpdatesStatusToRejectedAsync()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User { FirstName = "Jane", LastName = "Lecturer", Role = RoleType.Lecturer };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var claim = new Claim
            {
                UserId = user.Id,
                MonthYear = new DateTime(2024, 3, 1),
                Hours = 30,
                Rate = 250,
                Status = ClaimStatus.Pending
            };

            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            // Act
            claim.Status = ClaimStatus.Rejected;
            context.Claims.Update(claim);
            await context.SaveChangesAsync();

            // Assert
            var updatedClaim = await context.Claims.FindAsync(claim.Id);
            Assert.Equal(ClaimStatus.Rejected, updatedClaim.Status);
        }

        [Fact]
        public async Task GetPendingClaims_ReturnsOnlySubmittedAndPendingClaimsAsync()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User { FirstName = "Test", LastName = "User", Role = RoleType.Lecturer };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var submittedClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Submitted };
            var pendingClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Pending };
            var approvedClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Approved };

            context.Claims.AddRange(submittedClaim, pendingClaim, approvedClaim);
            await context.SaveChangesAsync();

            // Act
            var pendingClaims = await context.Claims
                .Where(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.Pending)
                .ToListAsync();

            // Assert
            Assert.Equal(2, pendingClaims.Count);
            Assert.Contains(pendingClaims, c => c.Status == ClaimStatus.Submitted);
            Assert.Contains(pendingClaims, c => c.Status == ClaimStatus.Pending);
            Assert.DoesNotContain(pendingClaims, c => c.Status == ClaimStatus.Approved);
        }

        [Fact]
        public async Task AddDocumentToClaim_LinksDocumentCorrectlyAsync()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User { FirstName = "Test", LastName = "Lecturer", Role = RoleType.Lecturer };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var claim = new Claim { UserId = user.Id, Status = ClaimStatus.Submitted };
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            var document = new Document
            {
                ClaimId = claim.Id,
                FileName = "test_document.pdf",
                StoragePath = "uploads/1/document.pdf",
                FileSize = 1024,
                ContentType = "application/pdf",
                UploadDate = DateTime.Now
            };

            // Act
            context.Documents.Add(document);
            await context.SaveChangesAsync();

            // Assert
            var claimWithDocuments = await context.Claims
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.Id == claim.Id);

            Assert.NotNull(claimWithDocuments);
            Assert.Single(claimWithDocuments.Documents);
            Assert.Equal("test_document.pdf", claimWithDocuments.Documents.First().FileName);
        }

        [Fact]
        public void TotalAmount_CalculatedCorrectly()
        {
            // Arrange
            var claim = new Claim { Hours = 45, Rate = 300 };

            // Act & Assert
            Assert.Equal(13500, claim.TotalAmount);
        }

        [Fact]
        public async Task CoordinatorPending_ReturnsOnlySubmittedClaimsAsync()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User { FirstName = "Test", LastName = "User", Role = RoleType.Lecturer };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var submittedClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Submitted };
            var pendingClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Pending };

            context.Claims.AddRange(submittedClaim, pendingClaim);
            await context.SaveChangesAsync();

            // Act
            var coordinatorClaims = await context.Claims
                .Where(c => c.Status == ClaimStatus.Submitted)
                .ToListAsync();

            // Assert
            Assert.Single(coordinatorClaims);
            Assert.Contains(coordinatorClaims, c => c.Status == ClaimStatus.Submitted);
            Assert.DoesNotContain(coordinatorClaims, c => c.Status == ClaimStatus.Pending);
        }

        [Fact]
        public async Task ManagerPending_ReturnsOnlyPendingClaimsAsync()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User { FirstName = "Test", LastName = "User", Role = RoleType.Lecturer };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var submittedClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Submitted };
            var pendingClaim = new Claim { UserId = user.Id, Status = ClaimStatus.Pending };

            context.Claims.AddRange(submittedClaim, pendingClaim);
            await context.SaveChangesAsync();

            // Act
            var managerClaims = await context.Claims
                .Where(c => c.Status == ClaimStatus.Pending)
                .ToListAsync();

            // Assert
            Assert.Single(managerClaims);
            Assert.Contains(managerClaims, c => c.Status == ClaimStatus.Pending);
            Assert.DoesNotContain(managerClaims, c => c.Status == ClaimStatus.Submitted);
        }

        [Fact]
        public async Task UserWithClaims_HasCorrectRelationship()
        {
            // Arrange
            using var context = CreateContext();
            var user = new User
            {
                FirstName = "Michael",
                LastName = "Brown",
                Role = RoleType.Lecturer,
                HourlyRate = 320.00m
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var claim = new Claim
            {
                UserId = user.Id,
                Hours = 25,
                Rate = user.HourlyRate.Value,
                Status = ClaimStatus.Submitted
            };
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            // Act
            var userWithClaims = await context.Users
                .Include(u => u.Claims)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

            // Assert
            Assert.NotNull(userWithClaims);
            Assert.Single(userWithClaims.Claims);
            Assert.Equal(25, userWithClaims.Claims.First().Hours);
            Assert.Equal(320.00m, userWithClaims.Claims.First().Rate);
        }
    }
}