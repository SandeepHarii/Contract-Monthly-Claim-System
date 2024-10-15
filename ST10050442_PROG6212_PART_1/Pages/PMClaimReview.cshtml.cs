using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ST10050442_PROG6212_PART_1.Models;
using ST10050442_PROG6212_PART_1.Pages.Claims;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;

namespace ST10050442_PROG6212_PART_1.Pages
{
    [Authorize]
    public class PMClaimReviewModel : PageModel
    {
        private readonly ILogger<PMClaimReviewModel> _logger;
        private readonly UserManager<ApplicationUser> _userManager; // Assuming you have an ApplicationUser class

        public List<ClaimData> Claims { get; set; } = new List<ClaimData>();
        public string StatusMessage { get; set; } // To hold the status message
        public bool IsApproved { get; set; } // To determine if the last action was an approval

        public PMClaimReviewModel(ILogger<PMClaimReviewModel> logger, UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _userManager = userManager;
        }

        public async Task OnGetAsync()
        {
            await FetchClaimsAsync();
        }

        public async Task<IActionResult> OnPostAsync(string action, int claimId)
        {
            var user = await _userManager.GetUserAsync(User); // Get the currently logged-in user
            var firstName = user.FirstName; // Assuming these properties exist in ApplicationUser
            var lastName = user.LastName;

            if (action == "approve")
            {
                await UpdateClaimStatusAsync(claimId, "Approved", $"{firstName} {lastName}");
                StatusMessage = $"Claim ID {claimId} has been approved by {firstName} {lastName}.";
                IsApproved = true;
            }
            else if (action == "reject")
            {
                await UpdateClaimStatusAsync(claimId, "Rejected", $"{firstName} {lastName}");
                StatusMessage = $"Claim ID {claimId} has been rejected by {firstName} {lastName}.";
                IsApproved = false;
            }

            await FetchClaimsAsync(); // Refresh claims after approval/rejection
            return Page(); // Return the same page
        }

        private async Task FetchClaimsAsync()
        {
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                    SELECT 
                        c.ClaimID, 
                        c.StaffID, 
                        l.FirstName + ' ' + l.LastName AS SubmitterName, 
                        c.HoursWorked, 
                        c.TotalAmount, 
                        RTRIM(SUBSTRING(c.SupportingDocument, 17, LEN(c.SupportingDocument) - 16)) AS SupportingDocument,
                        c.ClaimSubmissionDate, 
                        c.FirstApprovalStatus, 
                        c.FirstApprovalDate, 
                        c.Description, 
                        c.FirstApproverName,
                        c.SecondApprovalStatus,
                        c.SecondApprovalDate,
                        c.SecondApproverName
                    FROM Claims c
                    JOIN Lecturer l ON c.StaffID = l.StaffID
                    WHERE SecondApprovalStatus = 'Pending';";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            ClaimData claim = new ClaimData
                            {
                                ClaimID = reader.GetInt32(0),
                                StaffID = reader.GetInt32(1),
                                FirstName = reader.GetString(2).Split(' ')[0], // First Name
                                LastName = reader.GetString(2).Split(' ')[1], // Last Name
                                HoursWorked = reader.GetDecimal(3),
                                TotalAmount = reader.GetDecimal(4),
                                SupportingDocument = reader.GetString(5),
                                ClaimSubmissionDate = reader.GetDateTime(6),
                                FirstApprovalStatus = reader.IsDBNull(7) ? null : reader.GetString(7),
                                FirstApprovalDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Description = reader.GetString(9),
                                FirstApproverName = reader.IsDBNull(10) ? null : reader.GetString(10),
                                SecondApprovalStatus = reader.IsDBNull(11) ? null : reader.GetString(11),
                                SecondApprovalDate = reader.IsDBNull(12) ? (DateTime?)null : reader.GetDateTime(12),
                                SecondApproverName = reader.IsDBNull(13) ? null : reader.GetString(13),
                            };

                            Claims.Add(claim);
                        }
                    }
                }
            }
        }

        private async Task UpdateClaimStatusAsync(int claimId, string status, string approverName)
        {
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string query = "UPDATE Claims SET SecondApprovalStatus = @Status, SecondApprovalDate = @ApprovalDate, SecondApproverName = @ApproverName WHERE ClaimID = @ClaimID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                    command.Parameters.AddWithValue("@ApproverName", approverName);
                    command.Parameters.AddWithValue("@ClaimID", claimId);

                    await command.ExecuteNonQueryAsync();
                    _logger.LogInformation("Claim ID {ClaimID} updated to {Status} by {ApproverName}.", claimId, status, approverName);
                }
            }
        }
    }
}
