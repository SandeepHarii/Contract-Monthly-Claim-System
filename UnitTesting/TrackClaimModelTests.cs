using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Moq;
using ST10050442_PROG6212_PART_1.Pages;
using System.Threading.Tasks;
using Xunit;

namespace ST10050442_PROG6212_PART_1.Tests
{
    public class TrackClaimModelTests
    {
        private Mock<ILogger<TrackClaimModel>> _trackClaimLoggerMock;

        public TrackClaimModelTests()
        {
            // Mock logger initialization for TrackClaimModel
            _trackClaimLoggerMock = new Mock<ILogger<TrackClaimModel>>();
        }

        [Fact]
        public async Task TrackClaim_OnGetAsync_FetchesClaimsSuccessfully()
        {
            // Arrange
            var trackClaimModel = new TrackClaimModel(_trackClaimLoggerMock.Object);

            // Act
            await trackClaimModel.OnGetAsync();

            // Assert
            Assert.NotNull(trackClaimModel.Claims);
            Assert.All(trackClaimModel.Claims, claim => Assert.NotNull(claim.FirstName));
        }
    }
}
