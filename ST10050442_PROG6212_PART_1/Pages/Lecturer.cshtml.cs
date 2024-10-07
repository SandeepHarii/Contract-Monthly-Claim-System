using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ST10050442_PROG6212_PART_1.Models;

namespace ST10050442_PROG6212_PART_1.Pages
{
 
    [Authorize]
    public class LecturerModel : PageModel
    {
        private readonly UserManager<ApplicationUser> userManager;

        public ApplicationUser? Lecturer { get; set; }

        public LecturerModel(UserManager<ApplicationUser>userManager)
        {
            this.userManager = userManager;
        }

        public void OnGet()
        {
            var task = userManager.GetUserAsync(User);      
            task.Wait();
            Lecturer = task.Result;
        }
    }
}
