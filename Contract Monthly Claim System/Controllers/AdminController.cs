using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Hubs;
using Contract_Monthly_Claim_System.Models;
using Contract_Monthly_Claim_System.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Contract_Monthly_Claim_System.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<ClaimHub> _hubContext;

        public AdminController(ApplicationDbContext context, IHubContext<ClaimHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // Admin dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        // Coordinator view: claims submitted by lecturers
        public async Task<IActionResult> CoordinatorPending()
        {
            var pendingClaims = await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Submitted)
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
                HasDocuments = c.Documents.Any()
            }).ToList();

            ViewBag.Role = "Coordinator";
            return View("Pending", viewModel);
        }

        // Manager view: claims verified by coordinator
        public async Task<IActionResult> ManagerPending()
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
                HasDocuments = c.Documents.Any()
            }).ToList();

            ViewBag.Role = "Manager";
            return View("Pending", viewModel);
        }

        // Approved claims list
        public async Task<IActionResult> Approved()
        {
            var approvedClaims = await _context.Claims
                .Where(c => c.Status == ClaimStatus.Approved)
                .OrderByDescending(c => c.SubmitDate)
                .ToListAsync();

            return View(approvedClaims);
        }

        // Coordinator verifies claim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyClaim(int claimId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
            {
                TempData["ErrorMessage"] = "Claim not found.";
                return RedirectToAction("CoordinatorPending");
            }

            claim.Status = ClaimStatus.Pending;
            _context.Claims.Update(claim);

            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = 1, // Coordinator ID
                Decision = ApprovalDecision.Approved,
                Comments = "Verified by coordinator",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ClaimUpdated", claimId, "Pending");

            TempData["SuccessMessage"] = $"Claim #{claimId} verified and sent to manager.";
            return RedirectToAction("CoordinatorPending");
        }

        // Manager approves claim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveClaim(int claimId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
            {
                TempData["ErrorMessage"] = "Claim not found.";
                return RedirectToAction("ManagerPending");
            }

            claim.Status = ClaimStatus.Approved;
            _context.Claims.Update(claim);

            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = 2, // Manager ID
                Decision = ApprovalDecision.Approved,
                Comments = "Approved by manager",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ClaimUpdated", claimId, "Approved");

            TempData["SuccessMessage"] = $"Claim #{claimId} approved successfully.";
            return RedirectToAction("ManagerPending");
        }

        // Reject claim (used by both Coordinator and Manager)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectClaim(int claimId, string role)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
            {
                TempData["ErrorMessage"] = "Claim not found.";
                return RedirectToAction(role == "Coordinator" ? "CoordinatorPending" : "ManagerPending");
            }

            claim.Status = ClaimStatus.Rejected;
            _context.Claims.Update(claim);

            _context.Approvals.Add(new Approval
            {
                ClaimId = claimId,
                ApproverId = role == "Coordinator" ? 1 : 2,
                Decision = ApprovalDecision.Rejected,
                Comments = $"Rejected by {role.ToLower()}",
                DecisionDate = DateTime.Now
            });

            await _context.SaveChangesAsync();
            await _hubContext.Clients.All.SendAsync("ClaimUpdated", claimId, "Rejected");

            TempData["SuccessMessage"] = $"Claim #{claimId} has been rejected.";
            return RedirectToAction(role == "Coordinator" ? "CoordinatorPending" : "ManagerPending");
        }

        // View full claim details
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
