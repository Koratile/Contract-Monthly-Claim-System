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
                return View(model);
            }

            // Determine lecturer name from session (fallback)
            var lecturerName = HttpContext.Session.GetString("UserName") ?? "Lecturer";

            // Create Claim and add to repository
            var claim = new Claim
            {
                LecturerName = lecturerName,
                MonthYear = new DateTime(model.MonthYear.Year, model.MonthYear.Month, 1),
                Hours = model.HoursWorked,
                Rate = model.HourlyRate,
                Status = ClaimStatus.Submitted
            };

            ClaimRepository.Add(claim);

            TempData["SuccessMessage"] = "Claim submitted successfully (in-memory).";
            return RedirectToAction("History");
        }

        // Show lecturer's claims
        public IActionResult History()
        {
            var lecturerName = HttpContext.Session.GetString("UserName") ?? "Lecturer";
            var myClaims = ClaimRepository.GetByLecturer(lecturerName).OrderByDescending(c => c.SubmitDate).ToList();
            return View(myClaims);
        }
    }
}
