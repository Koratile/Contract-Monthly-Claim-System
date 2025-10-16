using Microsoft.AspNetCore.SignalR;

namespace Contract_Monthly_Claim_System.Hubs
{
    public class ClaimHub : Hub
    {
        public async Task NotifyClaimUpdated(int claimId, string newStatus)
        {
            await Clients.All.SendAsync("ClaimUpdated", claimId, newStatus);
        }
    }
}