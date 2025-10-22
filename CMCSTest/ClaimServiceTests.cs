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
        public async Task SubmitClaim_ValidData_CreatesClaimAsync()
        {
            // Arrange
            using var context = CreateContext();
            var lecturerName = "Dr. Test Lecturer";

            var claim = new Claim
            {
                LecturerName = lecturerName,
                MonthYear = new DateTime(2024, 3, 1),
                Hours = 40,
                Rate = 250,
                Status = ClaimStatus.Submitted,
                SubmitDate = DateTime.Now
            };

            // Act
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            // Assert
            var savedClaim = await context.Claims.FirstOrDefaultAsync(c => c.LecturerName == lecturerName);
            Assert.NotNull(savedClaim);
            Assert.Equal(40, savedClaim.Hours);
            Assert.Equal(ClaimStatus.Submitted, savedClaim.Status);
            Assert.Equal(10000, savedClaim.TotalAmount);
        }

        [Fact]
        public async Task ApproveClaim_UpdatesStatusToApprovedAsync()
        {
            // Arrange
            using var context = CreateContext();
            var claim = new Claim
            {
                LecturerName = "John Lecturer",
                MonthYear = new DateTime(2024, 3, 1),
                Hours = 35,
                Rate = 250,
                Status = ClaimStatus.Pending
            };

            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            // Act
            claim.Status = ClaimStatus.Approved;
            context.Claims.Update(claim);
            await context.SaveChangesAsync();

            // Assert
            var updatedClaim = await context.Claims.FindAsync(claim.Id);
            Assert.Equal(ClaimStatus.Approved, updatedClaim.Status);
        }

        [Fact]
        public async Task RejectClaim_UpdatesStatusToRejectedAsync()
        {
            // Arrange
            using var context = CreateContext();
            var claim = new Claim
            {
                LecturerName = "Jane Lecturer",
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
            var submittedClaim = new Claim { LecturerName = "Submitted", Status = ClaimStatus.Submitted };
            var pendingClaim = new Claim { LecturerName = "Pending", Status = ClaimStatus.Pending };
            var approvedClaim = new Claim { LecturerName = "Approved", Status = ClaimStatus.Approved };

            context.Claims.AddRange(submittedClaim, pendingClaim, approvedClaim);
            await context.SaveChangesAsync();

            // Act
            var pendingClaims = await context.Claims
                .Where(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.Pending)
                .ToListAsync();

            // Assert
            Assert.Equal(2, pendingClaims.Count);
            Assert.Contains(pendingClaims, c => c.LecturerName == "Submitted");
            Assert.Contains(pendingClaims, c => c.LecturerName == "Pending");
            Assert.DoesNotContain(pendingClaims, c => c.LecturerName == "Approved");
        }

        [Fact]
        public async Task AddDocumentToClaim_LinksDocumentCorrectlyAsync()
        {
            // Arrange
            using var context = CreateContext();
            var claim = new Claim { LecturerName = "Test Lecturer", Status = ClaimStatus.Submitted };
            context.Claims.Add(claim);
            await context.SaveChangesAsync();

            var document = new Document
            {
                ClaimId = claim.Id,
                FileName = "test_document.pdf",
                StoragePath = "uploads/1/document.pdf",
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
            var submittedClaim = new Claim { LecturerName = "Submitted", Status = ClaimStatus.Submitted };
            var pendingClaim = new Claim { LecturerName = "Pending", Status = ClaimStatus.Pending };

            context.Claims.AddRange(submittedClaim, pendingClaim);
            await context.SaveChangesAsync();

            // Act
            var coordinatorClaims = await context.Claims
                .Where(c => c.Status == ClaimStatus.Submitted)
                .ToListAsync();

            // Assert
            Assert.Single(coordinatorClaims);
            Assert.Contains(coordinatorClaims, c => c.LecturerName == "Submitted");
            Assert.DoesNotContain(coordinatorClaims, c => c.LecturerName == "Pending");
        }

        [Fact]
        public async Task ManagerPending_ReturnsOnlyPendingClaimsAsync()
        {
            // Arrange
            using var context = CreateContext();
            var submittedClaim = new Claim { LecturerName = "Submitted", Status = ClaimStatus.Submitted };
            var pendingClaim = new Claim { LecturerName = "Pending", Status = ClaimStatus.Pending };

            context.Claims.AddRange(submittedClaim, pendingClaim);
            await context.SaveChangesAsync();

            // Act
            var managerClaims = await context.Claims
                .Where(c => c.Status == ClaimStatus.Pending)
                .ToListAsync();

            // Assert
            Assert.Single(managerClaims);
            Assert.Contains(managerClaims, c => c.LecturerName == "Pending");
            Assert.DoesNotContain(managerClaims, c => c.LecturerName == "Submitted");
        }
    }
}