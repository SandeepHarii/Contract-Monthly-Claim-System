using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http; // Import this for session handling
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging; // Import for logging

namespace ST10050442_PROG6212_PART_1.Pages
{
    public class TrackClaimModel : PageModel
    {
        private readonly ILogger<TrackClaimModel> _logger;

        public TrackClaimModel(ILogger<TrackClaimModel> logger)
        {
            _logger = logger;
        }

        public List<ClaimData> Claims { get; set; } = new List<ClaimData>();
        public ClaimData Claim { get; set; } = new ClaimData(); // Initialize ClaimData object

        public async Task OnGetAsync()
        {
            try
            {
                int staffID = GetLoggedInLecturerStaffID(); // Retrieve Staff ID from session
                string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                        SELECT 
                            c.StaffID, 
                            l.FirstName, 
                            l.LastName, 
                            c.ClaimID, 
                            c.ClaimSubmissionDate, 
                            c.FirstApprovalStatus, 
                            c.FirstApprovalDate, 
                            c.SecondApprovalStatus, 
                            c.SecondApprovalDate, 
                            c.FinalApprovalStatus,  
                            c.HoursWorked, 
                            c.HourlyRate, 
                            c.TotalAmount, 
                            RTRIM(SUBSTRING(c.SupportingDocument, 17, LEN(c.SupportingDocument) - 16)) AS SupportingDocument,
                            c.Description
                        FROM 
                            Claims c
                        JOIN 
                            Lecturer l ON c.StaffID = l.StaffID
                        WHERE 
                            l.StaffID = @StaffID"; // Filter by the logged-in lecturer's StaffID

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StaffID", staffID); // Use the dynamic StaffID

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
                                    SecondApprovalStatus = reader.IsDBNull(7) ? null : reader.GetString(7), // Second Approval Status
                                    SecondApprovalDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8), // Second Approval Date
                                    FinalApprovalStatus = reader.IsDBNull(9) ? null : reader.GetString(9), // Final Approval Status
                                    HoursWorked = reader.GetDecimal(10), // Hours Worked
                                    HourlyRate = reader.GetDecimal(11), // Hourly Rate
                                    TotalAmount = reader.GetDecimal(12), // Total Amount
                                    SupportingDocument = reader.IsDBNull(13) ? null : reader.GetString(13), // Supporting Document
                                    Description = reader.IsDBNull(14) ? null : reader.GetString(14) // Description
                                };

                                // Log claim details for debugging
                                LogClaimDetails(claim);

                                Claims.Add(claim); // Add claim to the list
                            }
                        }
                    }
                }

                // Update Final Approval Status for all claims after loading
                foreach (var claim in Claims)
                {
                    await UpdateFinalApprovalStatus(claim.ClaimID);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching claims: {Message}", ex.Message);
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

        private async Task UpdateFinalApprovalStatus(int claimId)
        {
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string updateQuery = @"
                   UPDATE Claims
                   SET FinalApprovalStatus = 
                       CASE 
                           WHEN FirstApprovalStatus = 'Rejected' OR SecondApprovalStatus = 'Rejected' THEN 'Rejected'
                           WHEN FirstApprovalStatus = 'Approved' AND SecondApprovalStatus = 'Approved' THEN 'Approved'
                           WHEN FirstApprovalStatus = 'Pending' OR SecondApprovalStatus = 'Pending' THEN 'Pending'
                           ELSE 'Pending' -- Default case if none of the above conditions are met
                       END
                   WHERE ClaimID = @ClaimID
                ";

                using (SqlCommand command = new SqlCommand(updateQuery, connection))
                {
                    command.Parameters.AddWithValue("@ClaimID", claimId); // Use the specific ClaimID
                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        private void LogClaimDetails(ClaimData claim)
        {
            // Log claim details for debugging
            _logger.LogInformation("***************************************************************************************************");
            _logger.LogInformation("Passed SQL select: " +
                "\nStaffID: {StaffID}, " +
                "\nFirstName: {FirstName}, " +
                "\nLastName: {LastName}, " +
                "\nClaimSubmissionDate: {ClaimSubmissionDate}, " +
                "\nHoursWorked: {HoursWorked}, " +
                "\nHourlyRate: {HourlyRate}, " +
                "\nTotalAmount: {TotalAmount}, " +
                "\nSupportingDocument: {SupportingDocument}, " +
                "\nDescription: {Description}",
                claim.StaffID,
                claim.FirstName,
                claim.LastName,
                claim.ClaimSubmissionDate,
                claim.HoursWorked,
                claim.HourlyRate,
                claim.TotalAmount,
                claim.SupportingDocument,
                claim.Description);
            _logger.LogInformation("***************************************************************************************************");
        }
    }

    public class ClaimData
    {
        public int StaffID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ClaimID { get; set; }
        public DateTime ClaimSubmissionDate { get; set; } // Renamed from SubmissionDate
        public DateTime? FirstApprovalDate { get; set; }
        public string FirstApprovalStatus { get; set; }
        public string FirstApproverName { get; set; }
        public string SecondApproverName { get; set; }
        public DateTime? SecondApprovalDate { get; set; }
        public string SecondApprovalStatus { get; set; }
        public string FinalApprovalStatus { get; set; } // FinalApprovalDate removed
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string SupportingDocument { get; set; }
        public string Description { get; set; }
    }
}
