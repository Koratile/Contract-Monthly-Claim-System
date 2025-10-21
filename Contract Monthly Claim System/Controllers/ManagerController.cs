using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Hubs;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class ManagerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ClaimHub> _hubContext;

        public ManagerController(ApplicationDbContext context, IHubContext<ClaimHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Pending()
        {
            var pendingClaims = await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Pending)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            var viewModel = pendingClaims.Select(c => new PendingClaimViewModel
            {
                ClaimId = c.Id,
                LecturerName = c.LecturerName,
                MonthYear = c.MonthYear,
                Hours = c.Hours,
                Rate = c.Rate,
                SubmitDate = c.SubmitDate,
                AdditionalNotes = c.AdditionalNotes,
                HasDocuments = c.Documents.Any(),
                DocumentCount = c.Documents.Count,
                Status = c.Status
            }).ToList();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveClaim(int claimId)
        {
            var claim = await _context.Claims.Include(c => c.Documents).FirstOrDefaultAsync(c => c.Id == claimId);
            if (claim == null || claim.Status != ClaimStatus.Pending)
            {
                TempData["ErrorMessage"] = "Invalid claim.";
                return RedirectToAction("Pending");
            }

            claim.Status = ClaimStatus.Approved;
            _context.Claims.Update(claim);
            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = 2,
                Decision = ApprovalDecision.Approved,
                Comments = "Approved by Manager",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Claim #{claimId} approved.";
            return RedirectToAction("Pending");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectClaim(int claimId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
            {
                TempData["ErrorMessage"] = "Claim not found.";
                return RedirectToAction("Pending");
            }

            claim.Status = ClaimStatus.Rejected;
            _context.Claims.Update(claim);
            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = 2,
                Decision = ApprovalDecision.Rejected,
                Comments = "Claim approved by academic manager - payment authorized ",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Claim #{claimId} has been rejected.";
            return RedirectToAction("Pending");
        }

        public async Task<IActionResult> Approved()
        {
            var approvedClaims = await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            return View(approvedClaims);
        }
    }
}

