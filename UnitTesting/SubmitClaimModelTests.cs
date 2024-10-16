using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ST10050442_PROG6212_PART_1.Pages;
using ST10050442_PROG6212_PART_1.Models;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace ST10050442_PROG6212_PART_1.Tests
{
    public class SubmitClaimModelTests
    {
        private Mock<ILogger<SubmitClaimModel>> _loggerMock;

        public SubmitClaimModelTests()
        {
            _loggerMock = new Mock<ILogger<SubmitClaimModel>>();
        }

        [Fact]
        public async Task SubmitClaim_OnPostAsync_SubmitsClaimSuccessfully()
        {
            // Arrange
            var submitClaimModel = new SubmitClaimModel(_loggerMock.Object);

            // Setup claim data
            submitClaimModel.Claim = new SubmitClaimModel.ClaimInput
            {
                StaffID = 1, // Example staff ID
                ClaimSubmissionDate = DateTime.Now,
                HoursWorked = 10, // Example hours worked
                HourlyRate = 10, // Example hourly rate
                TotalAmount = 100, // Expected total amount
                Description = "Sample Claim" // Description
            };

            // Act
            var result = await submitClaimModel.OnPostAsync();

            // Assert
            Assert.IsType<RedirectToPageResult>(result); // Check if redirected correctly
            Assert.Equal(100, submitClaimModel.Claim.TotalAmount); // Ensure the total amount is as expected
        }
    }
}