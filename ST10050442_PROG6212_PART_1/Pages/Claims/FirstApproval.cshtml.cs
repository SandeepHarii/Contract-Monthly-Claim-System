using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using ST10050442_PROG6212_PART_1.Models;
using System;

namespace ST10050442_PROG6212_PART_1.Pages.Claims
{
    [Authorize]
    public class FirstApprovalModel : PageModel
    {
        private readonly ILogger<FirstApprovalModel> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public List<ClaimData> Claims { get; set; } = new List<ClaimData>();
        public string StatusMessage { get; set; }
        public bool IsApproved { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FilterStatus { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? FilterStartDate { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? FilterEndDate { get; set; }
        [BindProperty(SupportsGet = true)]
        public string FilterName { get; set; }
        [BindProperty(SupportsGet = true)]
        public string FilterStaffID { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? FilterHoursWorked { get; set; }

        public FirstApprovalModel(ILogger<FirstApprovalModel> logger, UserManager<ApplicationUser> userManager)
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

            await FetchClaimsAsync();
            return Page();
        }

        private async Task FetchClaimsAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            int loggedInStaffID = user.StaffID;

            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                    SELECT 
                        c.ClaimID, c.StaffID, l.FirstName + ' ' + l.LastName AS SubmitterName, 
                        c.HoursWorked, c.TotalAmount, 
                        RTRIM(SUBSTRING(c.SupportingDocument, 17, LEN(c.SupportingDocument) - 16)) AS SupportingDocument,
                        c.ClaimSubmissionDate, c.FirstApprovalStatus, c.FirstApprovalDate, 
                        c.Description, c.FirstApproverName
                    FROM Claims c
                    JOIN Lecturer l ON c.StaffID = l.StaffID
                    WHERE FirstApprovalStatus = 'Pending' AND c.StaffID <> @StaffID";

                List<SqlParameter> parameters = new List<SqlParameter> { new SqlParameter("@StaffID", loggedInStaffID) };

                // Add filters if specified
                if (!string.IsNullOrEmpty(FilterStatus))
                {
                    query += " AND c.FirstApprovalStatus = @FilterStatus";
                    parameters.Add(new SqlParameter("@FilterStatus", FilterStatus));
                }

                if (FilterStartDate.HasValue)
                {
                    query += " AND c.ClaimSubmissionDate >= @FilterStartDate";
                    parameters.Add(new SqlParameter("@FilterStartDate", FilterStartDate.Value));
                }

                if (FilterEndDate.HasValue)
                {
                    query += " AND c.ClaimSubmissionDate <= @FilterEndDate";
                    parameters.Add(new SqlParameter("@FilterEndDate", FilterEndDate.Value));
                }

                if (!string.IsNullOrEmpty(FilterName))
                {
                    query += " AND (l.FirstName + ' ' + l.LastName) LIKE @FilterName";
                    parameters.Add(new SqlParameter("@FilterName", "%" + FilterName + "%"));
                }

                if (!string.IsNullOrEmpty(FilterStaffID))
                {
                    query += " AND c.StaffID LIKE @FilterStaffID";
                    parameters.Add(new SqlParameter("@FilterStaffID", "%" + FilterStaffID + "%"));
                }

                if (FilterHoursWorked.HasValue)
                {
                    query += " AND c.HoursWorked = @FilterHoursWorked";
                    parameters.Add(new SqlParameter("@FilterHoursWorked", FilterHoursWorked.Value));
                }

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters.ToArray());

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            ClaimData claim = new ClaimData
                            {
                                ClaimID = reader.GetInt32(0),
                                StaffID = reader.GetInt32(1),
                                FirstName = reader.GetString(2).Split(' ')[0],
                                LastName = reader.GetString(2).Split(' ')[1],
                                HoursWorked = reader.GetDecimal(3),
                                TotalAmount = reader.GetDecimal(4),
                                SupportingDocument = reader.GetString(5),
                                ClaimSubmissionDate = reader.GetDateTime(6),
                                FirstApprovalStatus = reader.IsDBNull(7) ? null : reader.GetString(7),
                                FirstApprovalDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                                Description = reader.GetString(9),
                                FirstApproverName = reader.IsDBNull(10) ? null : reader.GetString(10),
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
                string query = @"
                    UPDATE Claims
                    SET FirstApprovalStatus = @Status, FirstApprovalDate = @ApprovalDate, FirstApproverName = @ApproverName
                    WHERE ClaimID = @ClaimID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ClaimID", claimId);
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@ApprovalDate", DateTime.Now);
                    command.Parameters.AddWithValue("@ApproverName", approverName);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
