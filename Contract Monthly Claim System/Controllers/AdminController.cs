using Contract_Monthly_Claim_System.Models.ViewModel;
using Contract_Monthly_Claim_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Pending()
        {
            // Simulate pending claims (non-functional)
            var pendingClaims = new List<PendingClaimViewModel>
            {
                new PendingClaimViewModel
                {
                    ClaimId = 1,
                    LecturerName = "Dr. Smith",
                    MonthYear = new DateTime(2024, 2, 1),
                    Hours = 40,
                    Rate = 250,
                    SubmitDate = DateTime.Now.AddDays(-2)
                },
                new PendingClaimViewModel
                {
                    ClaimId = 2,
                    LecturerName = "Prof. Johnson",
                    MonthYear = new DateTime(2024, 2, 1),
                    Hours = 35,
                    Rate = 250,
                    SubmitDate = DateTime.Now.AddDays(-1)
                }
            };
            return View(pendingClaims);
        }

        public IActionResult Approved()
        {
            // Simulate approved claims (non-functional)
            var approvedClaims = new List<Claim>
            {
                new Claim { MonthYear = new DateTime(2024, 1, 1), Hours = 40, Status = ClaimStatus.Approved },
                new Claim { MonthYear = new DateTime(2023, 12, 1), Hours = 45, Status = ClaimStatus.Approved }
            };
            return View(approvedClaims);
        }

        [HttpPost]
        public IActionResult ApproveClaim(int claimId)
        {
            // Simulate approval (non-functional)
            TempData["SuccessMessage"] = "Claim approved successfully!";
            return RedirectToAction("Pending");
        }

        [HttpPost]
        public IActionResult RejectClaim(int claimId)
        {
            // Simulate rejection (non-functional)
            TempData["SuccessMessage"] = "Claim rejected!";
            return RedirectToAction("Pending");
        }
    }
}
