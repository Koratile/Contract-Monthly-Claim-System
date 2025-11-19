using Microsoft.EntityFrameworkCore;
using Contract_Monthly_Claim_System.Models;
using BCrypt.Net;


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
            // Configure relationships
            modelBuilder.Entity<Claim>()
                .HasMany(c => c.Documents)
                .WithOne(d => d.Claim)
                .HasForeignKey(d => d.ClaimId);

            modelBuilder.Entity<Claim>()
                .HasMany(c => c.Approvals)
                .WithOne(a => a.Claim)
                .HasForeignKey(a => a.ClaimId);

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