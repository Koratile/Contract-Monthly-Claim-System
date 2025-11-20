using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Contract_Monthly_Claim_System.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class LecturerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IHubContext<ClaimHub> _hubContext;
        private readonly IFileEncryptionService _encryptionService;

        public LecturerController(ApplicationDbContext context, IWebHostEnvironment environment, IHubContext<ClaimHub> hubContext, IFileEncryptionService encryptionService)
        {
            _context = context;
            _environment = environment;
            _hubContext = hubContext;
            _encryptionService = encryptionService;
        }

        // Lecturer dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: Show claim submission form with HR-set hourly rate
        public async Task<IActionResult> SubmitClaim()
        {
            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var user = await _context.Users.FindAsync(userId);

            if (user?.HourlyRate == null)
            {
                TempData["ErrorMessage"] = "Hourly rate not set. Please contact HR.";
                return RedirectToAction("Dashboard");
            }

            var model = new ClaimSubmissionViewModel
            {
                HourlyRate = user.HourlyRate.Value
            };

            return View(model);
        }

        // POST: Submit claim and upload supporting documents
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(ClaimSubmissionViewModel model)
        {
            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var user = await _context.Users.FindAsync(userId);

            // Enforce HR-set hourly rate
            if (user?.HourlyRate == null)
            {
                ModelState.AddModelError("", "Hourly rate not set. Please contact HR.");
                return View(model);
            }

            // Validate hours worked
            if (model.HoursWorked > 180)
            {
                ModelState.AddModelError("HoursWorked", "Hours worked cannot exceed 180 hours per month.");
                return View(model);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Create claim record
                    var claim = new Claim
                    {
                        UserId = userId,
                        MonthYear = model.MonthYear,
                        Hours = model.HoursWorked,
                        Rate = user.HourlyRate.Value,
                        Status = ClaimStatus.Submitted,
                        SubmitDate = DateTime.Now,
                        AdditionalNotes = model.AdditionalNotes
                    };

                    _context.Claims.Add(claim);
                    await _context.SaveChangesAsync();

                    // Upload and encrypt documents
                    if (model.Documents != null && model.Documents.Any())
                    {
                        await ProcessUploadedFiles(claim.Id, model.Documents);
                    }

                    TempData["SuccessMessage"] = "Monthly claim submitted successfully!";
                    return RedirectToAction("History");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error submitting claim: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred while submitting your claim. Please try again.");
                }
            }

            // Ensure hourly rate is preserved when returning to view
            model.HourlyRate = user.HourlyRate.Value;
            return View(model);
        }

        // GET: Upload a single document (optional)
        public IActionResult UploadDocuments()
        {
            return View();
        }

        // POST: Upload and encrypt a single document using binary encryption
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDocuments(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a file to upload.";
                return View();
            }

            var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                TempData["ErrorMessage"] = "Invalid file type. Only PDF, Word, Excel, and image files are allowed.";
                return View();
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                TempData["ErrorMessage"] = "File size exceeds 5MB limit.";
                return View();
            }

            try
            {
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "single");
                Directory.CreateDirectory(uploadsPath);

                var encryptedFileName = Guid.NewGuid().ToString() + fileExtension;
                var encryptedPath = Path.Combine(uploadsPath, encryptedFileName);

                using var stream = file.OpenReadStream();
                using var ms = new MemoryStream();
                await stream.CopyToAsync(ms);
                var fileBytes = ms.ToArray();
                var encryptedBytes = _encryptionService.EncryptBinary(fileBytes);

                await System.IO.File.WriteAllBytesAsync(encryptedPath, encryptedBytes);

                TempData["SuccessMessage"] = $"File '{file.FileName}' uploaded and encrypted successfully!";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading file: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred during file upload.";
                return View();
            }
        }

        // GET: View claim status (filtered by logged-in lecturer)
        public async Task<IActionResult> TrackStatus()
        {
            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var claims = await _context.Claims
                .Where(c => c.UserId == userId)
                .Include(c => c.Documents)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            return View(claims);
        }

        // GET: View claim history (filtered by logged-in lecturer)
        public async Task<IActionResult> History()
        {
            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var claims = await _context.Claims
                .Where(c => c.UserId == userId)
                .Include(c => c.Documents)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            return View(claims);
        }

        // Helper: Encrypt and save multiple uploaded files for a claim
        private async Task ProcessUploadedFiles(int claimId, List<IFormFile> files)
        {
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", claimId.ToString());
            Directory.CreateDirectory(uploadsPath);

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension)) continue;

                if (file.Length > 5 * 1024 * 1024) continue;

                try
                {
                    var encryptedFileName = Guid.NewGuid().ToString() + fileExtension;
                    var encryptedPath = Path.Combine(uploadsPath, encryptedFileName);

                    using var stream = file.OpenReadStream();
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    var encryptedBytes = _encryptionService.EncryptBinary(fileBytes);

                    await System.IO.File.WriteAllBytesAsync(encryptedPath, encryptedBytes);

                    var document = new Document
                    {
                        ClaimId = claimId,
                        FileName = Path.GetFileName(file.FileName),
                        StoragePath = Path.Combine("uploads", claimId.ToString(), encryptedFileName).Replace('\\', '/'),
                        FileSize = file.Length,
                        ContentType = file.ContentType,
                        UploadDate = DateTime.Now
                    };

                    _context.Documents.Add(document);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file {file.FileName}: {ex.Message}");
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}