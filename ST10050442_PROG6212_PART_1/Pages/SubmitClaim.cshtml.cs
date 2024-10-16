using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Collections.Generic;
using System.Linq; // Added for LINQ methods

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

            public int ClaimID { get; set; }

            [Required]
            [DataType(DataType.Date)]
            public DateTime ClaimSubmissionDate { get; set; }

            public string FirstApprovalStatus { get; set; } = "Pending";
            public DateTime? FirstApprovalDate { get; set; }  // Made nullable

            public string SecondApprovalStatus { get; set; } = "Pending";
            public DateTime? SecondApprovalDate { get; set; }  // Made nullable

            public string FinalApprovalStatus { get; set; } = "Pending";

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

        public async Task<IActionResult> OnPostAsync()
        {
            if (Claim.SupportingDocument != null)
            {
                // Restrict file size to 5MB (5 * 1024 * 1024 bytes)
                const long fileSizeLimit = 5 * 1024 * 1024;
                if (Claim.SupportingDocument.Length > fileSizeLimit)
                {
                    _logger.LogWarning("File size exceeds the 5MB limit: {FileSize} bytes.", Claim.SupportingDocument.Length);
                    ModelState.AddModelError("Claim.SupportingDocument", "File size must be 5MB or less.");
                }

                // Restrict file types to PDF, DOCX, XLSX, etc.
                var allowedFileTypes = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".zip", ".txt" };
                var fileExtension = Path.GetExtension(Claim.SupportingDocument.FileName).ToLower();
                if (!allowedFileTypes.Contains(fileExtension))
                {
                    _logger.LogWarning("Invalid file type: {FileExtension}. Allowed types: {AllowedFileTypes}", fileExtension, string.Join(", ", allowedFileTypes));
                    ModelState.AddModelError("Claim.SupportingDocument", "Only .pdf, .doc, .docx, .xls, .xlsx, .jpg, .jpeg, .png, .zip, and .txt file types are allowed.");
                }
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state is invalid during file upload.");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning("Validation Error: {ErrorMessage}", error.ErrorMessage);
                }
                return Page();
            }

            // Save the uploaded file to a specific location
            string filePath = "";
            if (Claim.SupportingDocument != null && Claim.SupportingDocument.Length > 0)
            {
                filePath = Path.Combine("wwwroot/uploads/", Claim.SupportingDocument.FileName);

                try
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Claim.SupportingDocument.CopyToAsync(stream);
                    }
                    _logger.LogInformation("File successfully uploaded to: {FilePath}", filePath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while saving the uploaded file.");
                    ErrorMessage = $"An error occurred while saving the file: {ex.Message}";
                    return Page();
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
                    string sql = "INSERT INTO Claims (StaffID, ClaimSubmissionDate, HoursWorked, HourlyRate, TotalAmount, SupportingDocument, " +
                                 "FirstApprovalStatus, FirstApprovalDate, SecondApprovalStatus, SecondApprovalDate, FinalApprovalStatus, Description) " +
                                 "VALUES (@StaffID, @ClaimSubmissionDate, @HoursWorked, @HourlyRate, @TotalAmount, @SupportingDocument, " +
                                 "@FirstApprovalStatus, @FirstApprovalDate, @SecondApprovalStatus, @SecondApprovalDate, @FinalApprovalStatus, @Description)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // Add parameters to avoid SQL injection
                        command.Parameters.AddWithValue("@StaffID", Claim.StaffID);
                        command.Parameters.AddWithValue("@ClaimSubmissionDate", Claim.ClaimSubmissionDate);
                        command.Parameters.AddWithValue("@HoursWorked", Claim.HoursWorked);
                        command.Parameters.AddWithValue("@HourlyRate", Claim.HourlyRate);
                        command.Parameters.AddWithValue("@TotalAmount", Claim.TotalAmount);
                        command.Parameters.AddWithValue("@SupportingDocument", filePath);
                        command.Parameters.AddWithValue("@FirstApprovalStatus", Claim.FirstApprovalStatus);
                        command.Parameters.AddWithValue("@FirstApprovalDate", DBNull.Value);  // Set as null
                        command.Parameters.AddWithValue("@SecondApprovalStatus", Claim.SecondApprovalStatus);
                        command.Parameters.AddWithValue("@SecondApprovalDate", DBNull.Value);  // Set as null
                        command.Parameters.AddWithValue("@FinalApprovalStatus", Claim.FinalApprovalStatus);
                        command.Parameters.AddWithValue("@Description", Claim.Description);

                        // Execute SQL insert command
                        command.ExecuteNonQuery();
                    }
                }

                // Detailed logging statement for SQL insert
                _logger.LogInformation("***************************************************************************************************");
                _logger.LogInformation("Passed SQL insert: " +
                    "\nStaffID: {StaffID}, " +
                    "\nSubmissionDate: {SubmissionDate}, " +
                    "\nHoursWorked: {HoursWorked}, " +
                    "\nHourlyRate: {HourlyRate}, " +
                    "\nTotalAmount: {TotalAmount}, " +
                    "\nSupportingDocument: {SupportingDocument}, " +
                    "\nFirstApprovalStatus: {FirstApprovalStatus}, " +
                    "\nFirstApprovalDate: null, " +  // Updated to reflect null
                    "\nSecondApprovalStatus: {SecondApprovalStatus}, " +
                    "\nSecondApprovalDate: null, " +  // Updated to reflect null
                    "\nFinalApprovalStatus: {FinalApprovalStatus}, " +
                    "\nDescription: {Description}",
                    Claim.StaffID,
                    Claim.ClaimSubmissionDate,
                    Claim.HoursWorked,
                    Claim.HourlyRate,
                    Claim.TotalAmount,
                    filePath,
                    Claim.FirstApprovalStatus,
                    Claim.SecondApprovalStatus,
                    Claim.FinalApprovalStatus,
                    Claim.Description);
                _logger.LogInformation("***************************************************************************************************");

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
