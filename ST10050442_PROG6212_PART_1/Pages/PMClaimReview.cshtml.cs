using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ST10050442_PROG6212_PART_1.Models;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace ST10050442_PROG6212_PART_1.Pages
{
    [Authorize]
    public class PMClaimReviewModel : PageModel
    {
        private readonly ILogger<PMClaimReviewModel> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public List<ClaimData> Claims { get; set; } = new List<ClaimData>();
        public string StatusMessage { get; set; }
        public bool IsApproved { get; set; }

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
            var user = await _userManager.GetUserAsync(User);
            var firstName = user.FirstName;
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
                        l.FirstName + ' ' + l.LastName AS SubmitterName, 
                        c.HoursWorked, 
                        c.TotalAmount, 
                        c.ClaimSubmissionDate, 
                        c.FirstApprovalStatus, 
                        c.Description,
                        c.SecondApprovalStatus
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
                                FirstName = reader.GetString(1).Split(' ')[0], // First Name
                                LastName = reader.GetString(1).Split(' ')[1], // Last Name
                                HoursWorked = reader.GetDecimal(2),
                                TotalAmount = reader.GetDecimal(3),
                                ClaimSubmissionDate = reader.GetDateTime(4),
                                FirstApprovalStatus = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Description = reader.GetString(6),
                                SecondApprovalStatus = reader.IsDBNull(7) ? null : reader.GetString(7),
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

                string query = "UPDATE Claims SET SecondApprovalStatus = @Status, SecondApprovalDate = @ApprovalDate WHERE ClaimID = @ClaimID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                    command.Parameters.AddWithValue("@ClaimID", claimId);

                    await command.ExecuteNonQueryAsync();
                    _logger.LogInformation("Claim ID {ClaimID} updated to {Status} by {ApproverName}.", claimId, status, approverName);
                }
            }
        }
    }
}
