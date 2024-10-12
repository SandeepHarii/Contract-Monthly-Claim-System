using Microsoft.AspNetCore.Identity;

namespace ST10050442_PROG6212_PART_1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public int StaffID { get; set; }  // Add this property to store the StaffID
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string EmailAddress { get; set; } = "";
        public int NQFLevel { get; set; }
        public string Password { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";
    }
}
