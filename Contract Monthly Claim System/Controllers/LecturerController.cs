using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class LecturerController : Controller
    {
        // Dashboard for lecturer (basic link hub)
        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: show form
        public IActionResult SubmitClaim()
        {
            var vm = new ClaimSubmissionViewModel();
            return View(vm);
        }

        // POST: submit and store in in-memory repository
        [HttpPost]
        public IActionResult SubmitClaim(ClaimSubmissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Non-functional placeholder
                TempData["SuccessMessage"] = "Claim submitted successfully!";
                return RedirectToAction("Dashboard");
            }
            return View(model);
        }

        public IActionResult UploadDocuments()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UploadDocuments(IFormFile file)
        {
            // Non-functional placeholder
            TempData["SuccessMessage"] = "Document uploaded successfully!";
            return RedirectToAction("Dashboard");
        }

        public IActionResult TrackStatus()
        {
            // Dummy claims for demonstration
            var claims = new List<Claim>
            {
                new Claim { Id = 1, MonthYear = new DateTime(2024, 1, 1), Hours = 40, Status = ClaimStatus.Approved },
                new Claim { Id = 2, MonthYear = new DateTime(2024, 2, 1), Hours = 35, Status = ClaimStatus.Pending },
                new Claim { Id = 3, MonthYear = new DateTime(2024, 3, 1), Hours = 20, Status = ClaimStatus.Rejected }
            };
            return View(claims);
        }
        // Show lecturer's claims
        public IActionResult History()
        {
            // Keep history as dummy data
            var claims = new List<Claim>
            {
                new Claim { MonthYear = new DateTime(2024, 1, 1), Hours = 40, Status = ClaimStatus.Approved },
                new Claim { MonthYear = new DateTime(2024, 2, 1), Hours = 35, Status = ClaimStatus.Pending }
            };
            return View(claims);
        }
    }
}
