using Contract_Monthly_Claim_System.Models;

public interface IClaimService
{
    Task<List<Claim>> GetClaimsByStatusAsync(ClaimStatus status);
    Task<Claim?> GetClaimWithDocumentsAsync(int claimId);
    Task<bool> UpdateClaimStatusAsync(int claimId, ClaimStatus newStatus, string approverRole, string comments);
}
