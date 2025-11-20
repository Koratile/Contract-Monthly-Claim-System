using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class HRController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HRController(ApplicationDbContext context)
        {
            _context = context;
        }

        // HR Dashboard
        public IActionResult Dashboard()
        {
            ViewBag.Role = "HR";

            var stats = new
            {
                TotalUsers = _context.Users.Count(),
                TotalLecturers = _context.Users.Count(u => u.Role == RoleType.Lecturer),
                TotalClaims = _context.Claims.Count(),
                PendingClaims = _context.Claims.Count(c => c.Status == ClaimStatus.Submitted || c.Status == ClaimStatus.Pending)
            };

            ViewBag.Stats = stats;
            return View();
        }

        // Manage Users
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users
                .Where(u => u.Role != RoleType.HR) // Don't show HR users in list
                .OrderBy(u => u.Role)
                .ThenBy(u => u.FirstName) // FIX: Use FirstName instead of Name
                .ThenBy(u => u.LastName)  // FIX: Add LastName for proper sorting
                .ToListAsync();
            return View(users);
        }

        // Add User
        public IActionResult AddUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View(model);
                }

                var user = new User
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                    Role = model.Role,
                    HourlyRate = model.Role == RoleType.Lecturer ? model.HourlyRate : null,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"User {model.FirstName} {model.LastName} added successfully!";
                return RedirectToAction("ManageUsers");
            }
            return View(model);
        }

        // Edit User
        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            var model = new UserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,  // FIX: Use FirstName instead of Name
                LastName = user.LastName,    // FIX: Add LastName
                Email = user.Email,
                Role = user.Role,
                HourlyRate = user.HourlyRate
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _context.Users.FindAsync(model.Id);
                if (user == null) return NotFound();

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.Role = model.Role;
                user.HourlyRate = model.Role == RoleType.Lecturer ? model.HourlyRate : null;

                if (!string.IsNullOrEmpty(model.Password))
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"User {model.FirstName} {model.LastName} updated successfully!";
                return RedirectToAction("ManageUsers");
            }
            return View(model);
        }

        // Toggle User Active Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            // FIX: Use FullName instead of Name
            TempData["SuccessMessage"] = $"User {user.FullName} {(user.IsActive ? "activated" : "deactivated")} successfully!";
            return RedirectToAction("ManageUsers");
        }

        // Reports View
        public async Task<IActionResult> Reports()
        {
            var claims = await _context.Claims
                .Include(c => c.User)
                .Include(c => c.Approvals)
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.ApprovedDate)
                .ToListAsync();

            return View(claims);
        }

        // ✅ Generate PDF Report (using PdfSharpCore)
        public async Task<IActionResult> GeneratePdfReport()
        {
            var claims = await _context.Claims
                .Include(c => c.User)
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.ApprovedDate)
                .ToListAsync();

            var doc = new PdfDocument();
            var page = doc.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            var fontHeader = new XFont("Verdana", 14, XFontStyle.Bold);
            var fontRow = new XFont("Verdana", 12);

            int y = 40;

            // Title
            gfx.DrawString("=== APPROVED CLAIMS REPORT ===", fontHeader, XBrushes.Black,
                new XRect(40, y, page.Width, page.Height), XStringFormats.TopLeft);
            y += 30;
            gfx.DrawString($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm}", fontRow, XBrushes.Black,
                new XRect(40, y, page.Width, page.Height), XStringFormats.TopLeft);
            y += 40;

            // Table headers
            gfx.DrawString("ID", fontHeader, XBrushes.Black, new XRect(40, y, 50, page.Height), XStringFormats.TopLeft);
            gfx.DrawString("Lecturer", fontHeader, XBrushes.Black, new XRect(90, y, 150, page.Height), XStringFormats.TopLeft);
            gfx.DrawString("Period", fontHeader, XBrushes.Black, new XRect(250, y, 100, page.Height), XStringFormats.TopLeft);
            gfx.DrawString("Hours", fontHeader, XBrushes.Black, new XRect(360, y, 60, page.Height), XStringFormats.TopLeft);
            gfx.DrawString("Rate", fontHeader, XBrushes.Black, new XRect(430, y, 80, page.Height), XStringFormats.TopLeft);
            gfx.DrawString("Amount", fontHeader, XBrushes.Black, new XRect(520, y, 100, page.Height), XStringFormats.TopLeft);
            y += 25;

            // Table rows
            foreach (var claim in claims)
            {
                gfx.DrawString(claim.Id.ToString(), fontRow, XBrushes.Black, new XRect(40, y, 50, page.Height), XStringFormats.TopLeft);
                gfx.DrawString(claim.LecturerName, fontRow, XBrushes.Black, new XRect(90, y, 150, page.Height), XStringFormats.TopLeft);
                gfx.DrawString(claim.MonthYear.ToString("MMM yyyy"), fontRow, XBrushes.Black, new XRect(250, y, 100, page.Height), XStringFormats.TopLeft);
                gfx.DrawString(claim.Hours.ToString(), fontRow, XBrushes.Black, new XRect(360, y, 60, page.Height), XStringFormats.TopLeft);
                gfx.DrawString($"R{claim.Rate}", fontRow, XBrushes.Black, new XRect(430, y, 80, page.Height), XStringFormats.TopLeft);
                gfx.DrawString($"R{claim.TotalAmount}", fontRow, XBrushes.Black, new XRect(520, y, 100, page.Height), XStringFormats.TopLeft);
                y += 20;
            }

            // Total
            y += 30;
            gfx.DrawString($"Total Amount: R{claims.Sum(c => c.TotalAmount)}", fontHeader, XBrushes.Black,
                new XRect(40, y, page.Width, page.Height), XStringFormats.TopLeft);

            using var ms = new MemoryStream();
            doc.Save(ms, false);
            return File(ms.ToArray(), "application/pdf", $"ClaimsReport_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }
    }
}