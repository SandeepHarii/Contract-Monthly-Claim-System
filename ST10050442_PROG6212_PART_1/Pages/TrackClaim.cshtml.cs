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
                        SELECT c.StaffID, l.FirstName, l.LastName, c.ClaimID, c.Status, c.SubmissionDate, c.ApprovalDate, c.HoursWorked, 
                               c.HourlyRate, c.TotalAmount, c.SupportingDocument, c.Description
                        FROM Claims c
                        JOIN Lecturer l ON c.StaffID = l.StaffID
                        WHERE l.StaffID = @StaffID"; // Filter by the logged-in lecturer's StaffID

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
                                    Status = reader.IsDBNull(4) ? null : reader.GetString(4), // Status
                                    SubmissionDate = reader.GetDateTime(5), // SubmissionDate
                                    ApprovalDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6), // ApprovalDate
                                    HoursWorked = reader.GetDecimal(7), // HoursWorked
                                    HourlyRate = reader.GetDecimal(8), // HourlyRate
                                    TotalAmount = reader.GetDecimal(9), // TotalAmount
                                    SupportingDocument = reader.IsDBNull(10) ? null : reader.GetString(10), // SupportingDocument
                                    Description = reader.IsDBNull(11) ? null : reader.GetString(11) // Description
                                };

                                // Log claim details for debugging
                                LogClaimDetails(claim);

                                Claims.Add(claim); // Add claim to the list
                            }
                        }
                    }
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

        private void LogClaimDetails(ClaimData claim)
        {
            // Log claim details for debugging
            _logger.LogInformation("***************************************************************************************************");
            _logger.LogInformation("Passed SQL insert: " +
                "\nStaffID: {StaffID}, " +
                "\nFirstName: {FirstName}, " +
                "\nLastName: {LastName}, " +
                "\nSubmissionDate: {SubmissionDate}, " +
                "\nHoursWorked: {HoursWorked}, " +
                "\nHourlyRate: {HourlyRate}, " +
                "\nTotalAmount: {TotalAmount}, " +
                "\nSupportingDocument: {SupportingDocument}, " +
                "\nDescription: {Description}",
                claim.StaffID,
                claim.FirstName,
                claim.LastName,
                claim.SubmissionDate,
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
        public int StaffID { get; set; } // StaffId
        public string FirstName { get; set; } // FirstName
        public string LastName { get; set; } // LastName
        public int ClaimID { get; set; }
        public string Status { get; set; }
        public DateTime SubmissionDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public decimal HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public decimal TotalAmount { get; set; }
        public string SupportingDocument { get; set; }
        public string Description { get; set; }
    }
}
