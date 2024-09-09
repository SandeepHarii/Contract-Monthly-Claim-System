using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace ST10050442_PROG6212_PART_1.Pages
{
    public class SubmitClaimModel : PageModel
    {
        [BindProperty]
        [Required]
        [DataType(DataType.Date)]
        public DateTime ClaimDate { get; set; }

        [BindProperty]
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid number of hours.")]
        public double HoursWorked { get; set; }

        [BindProperty]
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid hourly rate.")]
        public decimal HourlyRate { get; set; }

        [BindProperty]
        [Required]
        public decimal Amount { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Please upload a supporting document.")]
        public IFormFile SupportingDocument { get; set; }

        [BindProperty]
        [Required]
        [StringLength(500, ErrorMessage = "Description can't be longer than 500 characters.")]
        public string Description { get; set; }

        public async Task<IActionResult> OnPostSubmitAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Save the uploaded file to a specific location, e.g., Azure Files, or local directory
            if (SupportingDocument != null && SupportingDocument.Length > 0)
            {
                var filePath = Path.Combine("wwwroot/uploads", SupportingDocument.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await SupportingDocument.CopyToAsync(stream);
                }
            }

            // Perform other claim processing logic (e.g., saving details to the database)

            // Redirect to a confirmation page or display a success message
            return RedirectToPage("ClaimConfirmation");
        }
    }
}
