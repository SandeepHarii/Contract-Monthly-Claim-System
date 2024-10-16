using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ST10050442_PROG6212_PART_1.Pages; // Ensure this is the correct namespace for PMClaimReviewModel
using ST10050442_PROG6212_PART_1.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ST10050442_PROG6212_PART_1.Tests
{
    public class PMReviewClaimModelTests
    {
        private Mock<ILogger<PMClaimReviewModel>> _loggerMock; // Corrected type for logger
        private Mock<UserManager<ApplicationUser>> _userManagerMock;

        public PMReviewClaimModelTests()
        {
            // Initialize mocks
            _loggerMock = new Mock<ILogger<PMClaimReviewModel>>(); // Ensure this is for PMClaimReviewModel
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null);
        }

        [Fact]
        public async Task PMClaimReview_OnPostAsync_ApprovesClaimSuccessfully()
        {
            // Arrange
            var pmReviewClaimModel = new PMClaimReviewModel(
                _loggerMock.Object,
                _userManagerMock.Object
            );

            // Mock the UserManager to return a valid user
            var user = new ApplicationUser
            {
                FirstName = "John",
                LastName = "Doe",
                StaffID = 1 // Assuming StaffID is an int
            };
            _userManagerMock.Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                            .ReturnsAsync(user);

            // Setup Claims
            pmReviewClaimModel.Claims = new List<ClaimData>
            {
                new ClaimData { ClaimID = 1, Description = "Sample Claim" }
            };

            int claimId = 1;

            // Act
            var result = await pmReviewClaimModel.OnPostAsync("approve", claimId);

            // Assert
            Assert.IsType<PageResult>(result);
            Assert.True(pmReviewClaimModel.IsApproved);
            Assert.Contains("approved", pmReviewClaimModel.StatusMessage.ToLower());
        }

        [Fact]
        public async Task PMClaimReview_OnPostAsync_RejectsClaimSuccessfully()
        {
            // Arrange
            var pmReviewClaimModel = new PMClaimReviewModel(
                _loggerMock.Object,
                _userManagerMock.Object
            );

            // Mock the UserManager to return a valid user
            var user = new ApplicationUser
            {
                FirstName = "John",
                LastName = "Doe",
                StaffID = 1 // Assuming StaffID is an int
            };
            _userManagerMock.Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                            .ReturnsAsync(user);

            // Setup Claims
            pmReviewClaimModel.Claims = new List<ClaimData>
            {
                new ClaimData { ClaimID = 1, Description = "Sample Claim" }
            };

            int claimId = 1;

            // Act
            var result = await pmReviewClaimModel.OnPostAsync("reject", claimId);

            // Assert
            Assert.IsType<PageResult>(result);
            Assert.False(pmReviewClaimModel.IsApproved);
            Assert.Contains("rejected", pmReviewClaimModel.StatusMessage.ToLower());
        }
    }
}