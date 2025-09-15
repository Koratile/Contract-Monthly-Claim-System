using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class AdminController : Controller
    {
        // Admin dashboard (simple hub)
        public IActionResult Dashboard()
        {
            return View();
        }

        // Pending claims (pulls live claims)
        public IActionResult Pending()
        {
            var pending = ClaimRepository.GetPending()
                .Select(c => new PendingClaimViewModel
                {
                    ClaimId = c.Id,
                    LecturerName = c.LecturerName,
                    MonthYear = c.MonthYear,
                    Hours = c.Hours,
                    Rate = c.Rate,
                    SubmitDate = c.SubmitDate
                })
                .OrderByDescending(c => c.SubmitDate)
                .ToList();

            return View(pending);
        }

        // Approved claims list
        public IActionResult Approved()
        {
            var approved = ClaimRepository.GetAll()
                .Where(c => c.Status == ClaimStatus.Approved)
                .ToList();
            return View(approved);
        }

        // Approve a claim
        [HttpPost]
        public IActionResult ApproveClaim(int claimId)
        {
            var claim = ClaimRepository.Get(claimId);
            if (claim != null)
            {
                claim.Status = ClaimStatus.Approved;
                ClaimRepository.Update(claim);
                TempData["SuccessMessage"] = $"Claim {claimId} approved.";
            }
            return RedirectToAction("Pending");
        }

        // Reject a claim
        [HttpPost]
        public IActionResult RejectClaim(int claimId)
        {
            var claim = ClaimRepository.Get(claimId);
            if (claim != null)
            {
                claim.Status = ClaimStatus.Rejected;
                ClaimRepository.Update(claim);
                TempData["SuccessMessage"] = $"Claim {claimId} rejected.";
            }
            return RedirectToAction("Pending");
        }
    }
}
