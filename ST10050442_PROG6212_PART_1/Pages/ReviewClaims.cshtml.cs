using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http; // Include this for session handling

namespace ST10050442_PROG6212_PART_1.Pages
{
    public class ReviewClaimsModel : PageModel
    {
        private readonly ILogger<ReviewClaimsModel> _logger;

        public ReviewClaimsModel(ILogger<ReviewClaimsModel> logger)
        {
            _logger = logger;
        }

        public List<ClaimData> Claims { get; set; } = new List<ClaimData>();
        public ClaimData Claim { get; set; } = new ClaimData(); // Initialize ClaimData object

        public async Task OnGetAsync()
        {
            try
            {
                string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                    SELECT c.StaffID, l.FirstName, l.LastName, c.ClaimID, c.ClaimSubmissionDate, 
                           c.FirstApprovalStatus, c.FirstApprovalDate, c.HoursWorked, 
                           c.HourlyRate, c.TotalAmount, c.SupportingDocument, c.Description
                    FROM Claims c
                    JOIN Lecturer l ON c.StaffID = l.StaffID"; // Removed the WHERE clause

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                ClaimData claim = new ClaimData
                                {
                                    StaffID = reader.GetInt32(0), // StaffId
                                    FirstName = reader.GetString(1), // FirstName
                                    LastName = reader.GetString(2), // LastName
                                    ClaimID = reader.GetInt32(3), // ClaimID
                                    ClaimSubmissionDate = reader.GetDateTime(4), // ClaimSubmissionDate
                                    FirstApprovalStatus = reader.IsDBNull(5) ? null : reader.GetString(5), // First Approval Status
                                    FirstApprovalDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6), // First Approval Date
                                    HoursWorked = reader.GetDecimal(7), // Hours Worked
                                    HourlyRate = reader.GetDecimal(8), // Hourly Rate
                                    TotalAmount = reader.GetDecimal(9), // Total Amount
                                    SupportingDocument = reader.IsDBNull(10) ? null : reader.GetString(10), // Supporting Document
                                    Description = reader.IsDBNull(11) ? null : reader.GetString(11) // Description
                                };

                                Claims.Add(claim);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching claims data");
            }
        }

        // Handle approve claim
        public async Task<IActionResult> OnPostApproveClaim(int claimId) // Note: Ensure this matches your AJAX URL
        {
            _logger.LogInformation("Received request to approve claim. ClaimID: {ClaimID}", claimId);
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection established successfully.");

                    string query = "UPDATE Claims SET FirstApprovalStatus = 'Approved', FirstApprovalDate = @ApprovalDate WHERE ClaimID = @ClaimID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                        command.Parameters.AddWithValue("@ClaimID", claimId);

                        _logger.LogInformation("Executing command: {Query} with ClaimID: {ClaimID} and ApprovalDate: {ApprovalDate}",
                                               query, claimId, DateTime.Now);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        _logger.LogInformation("{RowsAffected} rows were updated.", rowsAffected);

                        if (rowsAffected == 0)
                        {
                            _logger.LogWarning("No rows updated. The ClaimID may not exist: {ClaimID}", claimId);
                            return new JsonResult(new { success = false, message = "No claim found with the provided ID." });
                        }

                        _logger.LogInformation("ClaimID: {ClaimID} has been approved successfully.", claimId);
                        return new JsonResult(new { success = true, message = "Claim approved successfully." });
                    }
                }
                catch (SqlException sqlEx)
                {
                    _logger.LogError(sqlEx, "SQL error occurred while approving claim with ClaimID: {ClaimID}.", claimId);
                    return new JsonResult(new { success = false, message = "SQL error occurred while approving the claim." });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing approval request for ClaimID: {ClaimID}.", claimId);
                    return new JsonResult(new { success = false, message = $"Error processing claim: {ex.Message}" });
                }
            }
        }

        // Handle reject claim
        public async Task<IActionResult> OnPostRejectClaim(int claimId) // Note: Ensure this matches your AJAX URL
        {
            _logger.LogInformation("Received request to reject claim. ClaimID: {ClaimID}", claimId);
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection established successfully.");

                    string query = "UPDATE Claims SET FirstApprovalStatus = 'Rejected', FirstApprovalDate = @ApprovalDate WHERE ClaimID = @ClaimID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                        command.Parameters.AddWithValue("@ClaimID", claimId);

                        _logger.LogInformation("Executing command: {Query} with ClaimID: {ClaimID} and ApprovalDate: {ApprovalDate}",
                                               query, claimId, DateTime.Now);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        _logger.LogInformation("{RowsAffected} rows were updated.", rowsAffected);

                        if (rowsAffected == 0)
                        {
                            _logger.LogWarning("No rows updated. The ClaimID may not exist: {ClaimID}", claimId);
                            return new JsonResult(new { success = false, message = "No claim found with the provided ID." });
                        }

                        _logger.LogInformation("ClaimID: {ClaimID} has been rejected successfully.", claimId);
                        return new JsonResult(new { success = true, message = "Claim rejected successfully." });
                    }
                }
                catch (SqlException sqlEx)
                {
                    _logger.LogError(sqlEx, "SQL error occurred while rejecting claim with ClaimID: {ClaimID}.", claimId);
                    return new JsonResult(new { success = false, message = "SQL error occurred while rejecting the claim." });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing rejection request for ClaimID: {ClaimID}.", claimId);
                    return new JsonResult(new { success = false, message = $"Error processing claim: {ex.Message}" });
                }
            }
        }

        private int GetLoggedInLecturerStaffID()
        {
            var staffIdString = HttpContext.Session.GetString("StaffID");
            _logger.LogInformation("Current StaffID in session: {StaffID}", staffIdString);

            if (int.TryParse(staffIdString, out int staffID))
            {
                return staffID;
            }

            throw new InvalidOperationException("StaffID not found in session.");
        }
    }
}
