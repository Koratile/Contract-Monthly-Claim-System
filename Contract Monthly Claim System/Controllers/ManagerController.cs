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

        //opens dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }

        // View claims verified by Coordinator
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

        // Approve only verified claims
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveClaim(int claimId)
        {
            var claim = await _context.Claims
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.Id == claimId);

            if (claim == null || claim.Status != ClaimStatus.Pending)
            {
                TempData["ErrorMessage"] = "Only verified claims can be approved.";
                return RedirectToAction("Pending");
            }

            claim.Status = ClaimStatus.Approved;
            claim.ApprovedDate = DateTime.Now; // ✅ This line ensures the Razor view can display approval date

            _context.Claims.Update(claim);

            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = 2,
                Decision = ApprovalDecision.Approved,
                Comments = "Approved by Academic Manager",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Claim #{claimId} approved.";
            return RedirectToAction("Pending");
        }


        // Reject any claim regardless of status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectClaim(int claimId)
        {
            var claim = await _context.Claims.Include(c => c.Documents).FirstOrDefaultAsync(c => c.Id == claimId);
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
                Comments = "Rejected by Academic Manager",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Claim #{claimId} has been rejected.";
            return RedirectToAction("Pending");
        }

        // View all approved claims with approval details
        public async Task<IActionResult> Approved()
        {
            var approvedClaims = await _context.Claims
                .Include(c => c.Documents)
                .Include(c => c.Approvals) // Required for Razor view
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            return View(approvedClaims);
        }

        // Optional: View full claim details
        public async Task<IActionResult> ClaimDetails(int id)
        {
            var claim = await _context.Claims
                .Include(c => c.Documents)
                .Include(c => c.Approvals)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null)
            {
                return NotFound();
            }

            return View(claim);
        }
    }
}
