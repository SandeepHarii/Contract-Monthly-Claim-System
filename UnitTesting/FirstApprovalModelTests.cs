using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ST10050442_PROG6212_PART_1.Pages.Claims;
using ST10050442_PROG6212_PART_1.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ST10050442_PROG6212_PART_1.Pages;

namespace ST10050442_PROG6212_PART_1.Tests
{
    public class FirstApprovalModelTests
    {
        private Mock<ILogger<FirstApprovalModel>> _firstApprovalLoggerMock;
        private Mock<UserManager<ApplicationUser>> _userManagerMock; // Mocking UserManager
        private Mock<ClaimsPrincipal> _userMock; // Mocking user principal

        public FirstApprovalModelTests()
        {
            // Mock logger initialization for FirstApprovalModel
            _firstApprovalLoggerMock = new Mock<ILogger<FirstApprovalModel>>();
            _userManagerMock = new Mock<UserManager<ApplicationUser>>(Mock.Of<IUserStore<ApplicationUser>>(), null, null, null, null, null, null, null, null);
            _userMock = new Mock<ClaimsPrincipal>();

            // Setup user mock
            var user = new ApplicationUser
            {
                FirstName = "John",
                LastName = "Doe",
                StaffID = 1 // Assuming StaffID is an int
            };

            // Mock behavior for getting user
            _userManagerMock.Setup(um => um.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
                            .ReturnsAsync(user);
        }

        [Fact]
        public async Task FirstApproval_OnGetAsync_FetchesClaimsSuccessfully()
        {
            // Arrange
            var firstApprovalModel = new FirstApprovalModel(
                _firstApprovalLoggerMock.Object,
                _userManagerMock.Object
            );

            // Mock the FetchClaimsAsync method
            firstApprovalModel.Claims.Add(new ClaimData { ClaimID = 1, Description = "Sample Claim" });
            firstApprovalModel.Claims.Add(new ClaimData { ClaimID = 2, Description = "Another Claim" });

            // Act
            await firstApprovalModel.OnGetAsync();

            // Assert
            Assert.NotNull(firstApprovalModel.Claims);
            Assert.All(firstApprovalModel.Claims, claim => Assert.NotNull(claim.Description));
        }

        [Fact]
        public async Task FirstApproval_OnPostAsync_ApprovesClaimSuccessfully()
        {
            // Arrange
            var firstApprovalModel = new FirstApprovalModel(
                _firstApprovalLoggerMock.Object,
                _userManagerMock.Object
            );
            firstApprovalModel.Claims.Add(new ClaimData { ClaimID = 1, Description = "Sample Claim" });
            int claimId = 1;

            // Act
            var result = await firstApprovalModel.OnPostAsync("approve", claimId);

            // Assert
            Assert.IsType<PageResult>(result);
            Assert.True(firstApprovalModel.IsApproved);
            Assert.Contains("approved", firstApprovalModel.StatusMessage.ToLower());
        }

        [Fact]
        public async Task FirstApproval_OnPostAsync_RejectsClaimSuccessfully()
        {
            // Arrange
            var firstApprovalModel = new FirstApprovalModel(
                _firstApprovalLoggerMock.Object,
                _userManagerMock.Object
            );
            firstApprovalModel.Claims.Add(new ClaimData { ClaimID = 1, Description = "Sample Claim" });
            int claimId = 1;

            // Act
            var result = await firstApprovalModel.OnPostAsync("reject", claimId);

            // Assert
            Assert.IsType<PageResult>(result);
            Assert.False(firstApprovalModel.IsApproved);
            Assert.Contains("rejected", firstApprovalModel.StatusMessage.ToLower());
        }
    }
}
