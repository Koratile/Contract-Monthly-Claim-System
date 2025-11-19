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

        // Constructor injection for database context, hosting environment, and SignalR hub
        public LecturerController(ApplicationDbContext context, IWebHostEnvironment environment, IHubContext<ClaimHub> hubContext, IFileEncryptionService encryptionService)
        {
            _context = context;
            _environment = environment;
            _hubContext = hubContext;
            _encryptionService = encryptionService;
        }

        // Dashboard for lecturer 
        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: show claim submission form
        public IActionResult SubmitClaim()
        {
            return View(new ClaimSubmissionViewModel());
        }

        // POST: Handle claim submission and file uploads
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(ClaimSubmissionViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userId = int.Parse(HttpContext.Session.GetString("UserId"));
                    var user = await _context.Users.FindAsync(userId);

                    // Validation: Max 180 hours per month
                    if (model.HoursWorked > 180)
                    {
                        ModelState.AddModelError("HoursWorked", "Hours worked cannot exceed 180 hours per month.");
                        return View(model);
                    }

                    // Create new claim entity - use User's hourly rate
                    var claim = new Claim
                    {
                        UserId = userId,
                        MonthYear = model.MonthYear,
                        Hours = model.HoursWorked,
                        Rate = user?.HourlyRate ?? 250m, // Use HR-set rate from User table
                        Status = ClaimStatus.Submitted,
                        SubmitDate = DateTime.Now,
                        AdditionalNotes = model.AdditionalNotes
                    };

                    // Save claim to database
                    _context.Claims.Add(claim);
                    await _context.SaveChangesAsync();

                    // Process uploaded documents if any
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

            return View(model);
        }


        //GET : Display document upload form
        public IActionResult UploadDocuments()
        {
            return View();
        }

        // POST: Handle single document upload with validation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDocuments(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a file to upload.";
                return View();
            }

            var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                TempData["ErrorMessage"] = "Invalid file type. Only PDF, Word, and Excel files are allowed.";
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

                using var reader = new StreamReader(file.OpenReadStream());
                var content = await reader.ReadToEndAsync();
                var encryptedContent = _encryptionService.Encrypt(content);

                await System.IO.File.WriteAllTextAsync(encryptedPath, encryptedContent);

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


        public async Task<IActionResult> TrackStatus()
        {
            
            // Retrieve all claims for lecturer with document info
            var claims = await _context.Claims
            .Include(c => c.Documents)
            .OrderByDescending(c => c.SubmitDate)
            .ToListAsync();

            return View(claims);
        }

        // Helper method to process multiple uploaded files for a claim
        private async Task ProcessUploadedFiles(int claimId, List<IFormFile> files)
        {
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", claimId.ToString());
            Directory.CreateDirectory(uploadsPath);

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                // Fix file extension validation (lecturer feedback)
                var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    Console.WriteLine($"Skipping file with invalid extension: {fileExtension}");
                    continue;
                }

                if (file.Length > 5 * 1024 * 1024)
                {
                    Console.WriteLine($"Skipping file that exceeds size limit: {file.FileName}");
                    continue;
                }

                try
                {
                    // Generate unique filename
                    var encryptedFileName = Guid.NewGuid().ToString() + fileExtension;
                    var encryptedPath = Path.Combine(uploadsPath, encryptedFileName);

                    // Handle file as binary data instead of text
                    using var stream = file.OpenReadStream();
                    using var ms = new MemoryStream();
                    await stream.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();

                    // Encrypt and save
                    var encryptedBytes = _encryptionService.EncryptBinary(fileBytes);
                    await System.IO.File.WriteAllBytesAsync(encryptedPath, encryptedBytes);

                    // Save document record to database
                    var document = new Document
                    {
                        ClaimId = claimId,
                        FileName = Path.GetFileName(file.FileName), // Keep original filename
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
                    // Continue with other files instead of failing completely
                }
            }

            await _context.SaveChangesAsync();
        }


        public async Task<IActionResult> History()
        {
            var claims = await _context.Claims
        .Include(c => c.Documents)
        .OrderByDescending(c => c.SubmitDate)
        .ToListAsync();

            return View(claims);
        }
    }
}
