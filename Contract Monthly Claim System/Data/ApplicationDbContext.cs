using Contract_Monthly_Claim_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Contract_Monthly_Claim_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Approval> Approvals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision to remove warnings
            modelBuilder.Entity<Claim>()
                .Property(c => c.Hours)
                .HasPrecision(8, 2); // Matches DECIMAL(8,2) in SQL

            modelBuilder.Entity<Claim>()
                .Property(c => c.Rate)
                .HasPrecision(10, 2); // Matches DECIMAL(10,2) in SQL

            modelBuilder.Entity<User>()
                .Property(u => u.HourlyRate)
                .HasPrecision(10, 2); // Matches DECIMAL(10,2) in SQL

            // Configure relationships
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.User)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.Claim)
                .WithMany(c => c.Documents)
                .HasForeignKey(d => d.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approval>()
                .HasOne(a => a.Claim)
                .WithMany(c => c.Approvals)
                .HasForeignKey(a => a.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Approval>()
                .HasOne(a => a.Approver)
                .WithMany()
                .HasForeignKey(a => a.ApproverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed initial HR user
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FirstName = "HR",
                    LastName = "Administrator",
                    Email = "hr@cmcs.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("hr123"),
                    Role = RoleType.HR,
                    HourlyRate = null,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                }
            );
        }
    }
}