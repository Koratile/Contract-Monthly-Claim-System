using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Hubs;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class CoordinatorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ClaimHub> _hubContext;

        public CoordinatorController(ApplicationDbContext context, IHubContext<ClaimHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }
        public IActionResult Index()
        {
            return View();
        }

        // Coordinator Dashboard
        public IActionResult Dashboard()
        {
            ViewBag.Role = "Coordinator";
            return View();
        }

        // View pending claims for verification
        public async Task<IActionResult> Pending()
        {
            var pendingClaims = await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Submitted)// Only submitted claims for coordinators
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

        // Verify claim (move to manager for final approval)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyClaim(int claimId)
        {
            var claim = await _context.Claims.Include(c => c.Documents).FirstOrDefaultAsync(c => c.Id == claimId);
            if (claim == null || claim.Status != ClaimStatus.Submitted)
            {
                TempData["ErrorMessage"] = "Invalid claim.";
                return RedirectToAction("Pending");
            }

            claim.Status = ClaimStatus.Pending; // Move to manager for final approval
            _context.Claims.Update(claim);
            _context.Approvals.Add(new Approval
            { 
                // Create approval record
                ClaimId = claimId,
                ApproverId = 1,
                Decision = ApprovalDecision.Approved,
                Comments = "Claim verified by programme coordinator - ready for manager approval",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Claim #{claimId} from {claim.LecturerName} has been verified and sent to Academic Manager for final approval.";
            return RedirectToAction("Pending");

        }

        // Reject claim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectClaim(int claimId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
            {
                TempData["ErrorMessage"] = $"Claim #{claimId} not found.";
                return RedirectToAction("Pending");
            }

            claim.Status = ClaimStatus.Rejected;
            _context.Claims.Update(claim);
            // Create rejection record
            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = 1,
                Decision = ApprovalDecision.Rejected,
                Comments = "Claim rejected by programme coordinator",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Claim #{claimId} has been rejected.";
            return RedirectToAction("Pending");
        }

        // View approved claims for Coordinator
        public async Task<IActionResult> Approved()
        {
            var approvedClaims = await _context.Claims
                .Include(c => c.Documents)
                .Include(c => c.Approvals)
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.ApprovedDate)
                .ToListAsync();

            var viewModel = approvedClaims.Select(c => new PendingClaimViewModel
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
