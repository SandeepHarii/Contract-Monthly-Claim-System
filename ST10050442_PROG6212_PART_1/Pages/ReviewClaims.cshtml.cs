using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;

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
                int staffID = GetLoggedInLecturerStaffID(); // Retrieve Staff ID from session
                string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                        SELECT c.StaffID, l.FirstName, l.LastName, c.ClaimID, c.Status, c.SubmissionDate, c.ApprovalDate, c.HoursWorked, 
                               c.HourlyRate, c.TotalAmount, c.SupportingDocument, c.Description
                        FROM Claims c
                        JOIN Lecturer l ON c.StaffID = l.StaffID"; 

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
                                    ClaimSubmissionDate = reader.GetDateTime(4), // SubmissionDate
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
            _logger.LogInformation("Passed SQL select: " +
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
                claim.ClaimSubmissionDate,
                claim.HoursWorked,
                claim.HourlyRate,
                claim.TotalAmount,
                claim.SupportingDocument,
                claim.Description);
            _logger.LogInformation("***************************************************************************************************");
        }
    }
}
