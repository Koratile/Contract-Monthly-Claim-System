using Contract_Monthly_Claim_System.Data;
using Contract_Monthly_Claim_System.Models;
using Microsoft.EntityFrameworkCore;

public class ClaimService : IClaimService
{
    private readonly ApplicationDbContext _context;

    public ClaimService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Claim>> GetClaimsByStatusAsync(ClaimStatus status)
    {
        return await _context.Claims
            .Include(c => c.Documents)
            .Where(c => c.Status == status)
            .OrderByDescending(c => c.SubmitDate)
            .ToListAsync();
    }

    public async Task<Claim?> GetClaimWithDocumentsAsync(int claimId)
    {
        return await _context.Claims
            .Include(c => c.Documents)
            .Include(c => c.Approvals)
            .FirstOrDefaultAsync(c => c.Id == claimId);
    }

    public async Task<bool> UpdateClaimStatusAsync(int claimId, ClaimStatus newStatus, string approverRole, string comments)
    {
        var claim = await _context.Claims.FindAsync(claimId);
        if (claim == null) return false;

        claim.Status = newStatus;
        _context.Claims.Update(claim);

        var approval = new Approval
        {
            ClaimId = claimId,
            ApproverId = approverRole == "Manager" ? 2 : 1,
            Decision = newStatus == ClaimStatus.Rejected ? ApprovalDecision.Rejected : ApprovalDecision.Approved,
            Comments = comments,
            DecisionDate = DateTime.Now
        };
        _context.Approvals.Add(approval);

        await _context.SaveChangesAsync();
        return true;
    }
}
