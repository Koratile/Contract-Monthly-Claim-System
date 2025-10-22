using Xunit;
using Contract_Monthly_Claim_System.Models;

namespace CMCSTest
{
    public class ClaimModelTests
    {
        [Fact]
        public void TotalAmount_ComputesCorrectly()
        {
            var claim = new Claim { Hours = 10, Rate = 250 };
            Assert.Equal(2500, claim.TotalAmount);
        }

        [Fact]
        public void Status_DefaultsToSubmitted()
        {
            var claim = new Claim();
            Assert.Equal(ClaimStatus.Submitted, claim.Status);
        }
    }
}
