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

        // Constructor injection for database context, hosting environment, and SignalR hub
        public LecturerController(ApplicationDbContext context, IWebHostEnvironment environment, IHubContext<ClaimHub> hubContext)
        {
            _context = context;
            _environment = environment;
            _hubContext = hubContext;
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
                    // Retrieve lecturer name from session
                    var lecturerName = HttpContext.Session.GetString("UserName") ?? "Unknown Lecturer";

                    // Create new claim entity
                    var claim = new Claim
                    {
                        LecturerName = lecturerName,
                        MonthYear = model.MonthYear,
                        Hours = model.HoursWorked,
                        Rate = model.HourlyRate,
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
                    // Log error and show user-friendly message
                    Console.WriteLine($"Error submitting claim: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred while submitting your claim. Please try again.");
                }
            }

            // Return form with validation errors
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
        public IActionResult UploadDocuments(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Please select a file to upload.";
                return View();
            }

            // Validate file extension
            var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                TempData["ErrorMessage"] = "Invalid file type. Please upload PDF, Word, Excel, or image files.";
                return View();
            }

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
            {
                TempData["ErrorMessage"] = "File size exceeds 5MB limit.";
                return View();
            }

            try
            {
                // Placeholder: In production, associate file with a specific claim
                TempData["SuccessMessage"] = $"File '{file.FileName}' uploaded successfully!";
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
            var lecturerName = HttpContext.Session.GetString("UserName") ?? "Unknown Lecturer";

            // Retrieve all claims for lecturer with document info
            var claims = await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.LecturerName == lecturerName)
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
                if (file.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx", ".jpg", ".jpeg", ".png" };
                    var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

                    // Skip invalid file types
                    if (!allowedExtensions.Contains(fileExtension))
                        continue;

                    // Skip oversized files
                    if (file.Length > 5 * 1024 * 1024)
                        continue;

                    // Generate unique filename and save to disk
                    var fileName = Guid.NewGuid().ToString() + fileExtension;
                    var filePath = Path.Combine(uploadsPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // Create document record and save to database
                    var document = new Document
                    {
                        ClaimId = claimId,
                        FileName = file.FileName,
                        StoragePath = Path.Combine("uploads", claimId.ToString(), fileName).Replace('\\', '/'),
                        FileSize = file.Length,
                        ContentType = file.ContentType,
                        UploadDate = DateTime.Now
                    };

                    _context.Documents.Add(document);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IActionResult> History()
        {
            var lecturerName = HttpContext.Session.GetString("UserName") ?? "Unknown Lecturer";
            var claims = await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.LecturerName == lecturerName)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            return View(claims);
        }
    }
}
