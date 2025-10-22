using Contract_Monthly_Claim_System.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Contract_Monthly_Claim_System.Hubs;
using Microsoft.EntityFrameworkCore;
using Contract_Monthly_Claim_System.Services;


namespace Contract_Monthly_Claim_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add MVC
            builder.Services.AddControllersWithViews();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();

            // Enable Session for storing user role
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Database Configuration
            var conn = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=cmcs.db";
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(conn));

            // SignalR for real-time updates
            builder.Services.AddSignalR();

            // Allow views to access HttpContext (for session in _Layout)
            builder.Services.AddHttpContextAccessor();

            // SignalR for real-time updates
            builder.Services.AddSignalR();

            //Services 
            builder.Services.AddScoped<IClaimService, ClaimService>();
            builder.Services.AddScoped<IFileEncryptionService, FileEncryptionService>();


            // Allow views to access HttpContext (for session in _Layout)
            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();

            // Ensure database is created
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.UseSession();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapHub<ClaimHub>("/claimHub");

            app.Run();
        }
    }
}
