using Contract_Monthly_Claim_System.Models.ViewModel;
using Contract_Monthly_Claim_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class LecturerController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult SubmitClaim()
        {
            return View(new ClaimSubmissionViewModel());
        }

        [HttpPost]
        public IActionResult SubmitClaim(ClaimSubmissionViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Simulate claim submission (non-functional)
                TempData["SuccessMessage"] = "Claim submitted successfully!";
                return RedirectToAction("Dashboard");
            }
            return View(model);
        }

        public IActionResult History()
        {
            // Simulate claim history (non-functional)
            var claims = new List<Claim>
            {
                new Claim { MonthYear = new DateTime(2024, 1, 1), Hours = 40, Status = ClaimStatus.Approved },
                new Claim { MonthYear = new DateTime(2024, 2, 1), Hours = 35, Status = ClaimStatus.Pending }
            };
            return View(claims);
        }
    }
}
