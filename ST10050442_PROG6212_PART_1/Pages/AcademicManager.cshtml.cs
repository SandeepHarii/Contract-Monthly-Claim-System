using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ST10050442_PROG6212_PART_1.Pages
{
    [Authorize(Roles = "AcademicManager")]
    public class AcademicManagerModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
