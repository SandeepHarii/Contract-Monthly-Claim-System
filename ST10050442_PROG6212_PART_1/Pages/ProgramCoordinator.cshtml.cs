using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ST10050442_PROG6212_PART_1.Pages
{
    [Authorize(Roles = "ProgramCoordinator")]
    public class ProgramCoordinatorModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
