using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Data.SqlClient;

namespace ST10050442_PROG6212_PART_1.Pages
{
    public class SubmitClaimModel : PageModel
    {

        private readonly ILogger<SubmitClaimModel> _logger;

        public SubmitClaimModel(ILogger<SubmitClaimModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public ClaimInput Claim { get; set; }
        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";

        public class ClaimInput
        {
            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Please enter your staff id")]
            public int StaffID { get; set; }

            [Required]
            [DataType(DataType.Date)]
            public DateTime SubmissionDate { get; set; }

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid number of hours.")]
            public double HoursWorked { get; set; }

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid hourly rate.")]
            public decimal HourlyRate { get; set; }

            [Required]
            [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid amount.")]
            public decimal TotalAmount { get; set; }

            [Required(ErrorMessage = "Please upload a supporting document.")]
            public IFormFile SupportingDocument { get; set; }

            [Required]
            [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
            public string Description { get; set; }
        }

        public async Task<IActionResult> OnPostSubmitAsync()
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state is invalid.");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning(error.ErrorMessage);
                }
                return Page();
            }

            // Save the uploaded file to a specific location
            string filePath = "";
            if (Claim.SupportingDocument != null && Claim.SupportingDocument.Length > 0)
            {
                filePath = Path.Combine("wwwroot/uploads/", Claim.SupportingDocument.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Claim.SupportingDocument.CopyToAsync(stream);
                }
            }

            try
            {
                // SQL connection string
                string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL insert query
                    string sql = "INSERT INTO Claims (StaffID, SubmissionDate, HoursWorked, HourlyRate, TotalAmount, SupportingDocument, Status, Description) " +
                                 "VALUES (@StaffID, @SubmissionDate, @HoursWorked, @HourlyRate, @TotalAmount, @SupportingDocument, @Status, @Description)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // Add parameters to avoid SQL injection
                        command.Parameters.AddWithValue("@StaffID", Claim.StaffID);
                        command.Parameters.AddWithValue("@SubmissionDate", Claim.SubmissionDate);
                        command.Parameters.AddWithValue("@HoursWorked", Claim.HoursWorked);
                        command.Parameters.AddWithValue("@HourlyRate", Claim.HourlyRate);
                        command.Parameters.AddWithValue("@TotalAmount", Claim.TotalAmount);
                        command.Parameters.AddWithValue("@SupportingDocument", filePath);
                        command.Parameters.AddWithValue("@Status", "Pending");
                        command.Parameters.AddWithValue("@Description", Claim.Description);

                        // Execute SQL insert command
                        command.ExecuteNonQuery();
                    }
                }

                Console.WriteLine();
                    _logger.LogInformation("***************************************************************************************************");
                        _logger.LogInformation("Passed SQL insert: " +
                            "\nStaffID: {StaffID}, " +
                            "\nSubmissionDate: {SubmissionDate}, " +
                            "\nHoursWorked: {HoursWorked}, " +
                            "\nHourlyRate: {HourlyRate}, " +
                            "\nTotalAmount: {TotalAmount}, " +
                            "\nSupportingDocument: {SupportingDocument}, " +
                            "\nDescription: {Description}",
                            Claim.StaffID,
                            Claim.SubmissionDate,
                            Claim.HoursWorked,
                            Claim.HourlyRate,
                            Claim.TotalAmount,
                            filePath,
                            Claim.Description);
                    _logger.LogInformation("***************************************************************************************************");
                Console.WriteLine();

                SuccessMessage = "Claim submitted successfully.";
                return RedirectToPage("ClaimConfirmation");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while submitting the claim.");
                ErrorMessage = $"An error occurred while submitting the claim: {ex.Message}";
                return Page();
            }
        }

    }
}