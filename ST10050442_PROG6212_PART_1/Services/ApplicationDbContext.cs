using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ST10050442_PROG6212_PART_1.Models;

namespace ST10050442_PROG6212_PART_1.Services
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)   
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var Lecturer = new IdentityRole("Lecturer");
            Lecturer.NormalizedName = "LECTURER";

            var ProgramCoordinator = new IdentityRole("ProgramCoordinator");
            ProgramCoordinator.NormalizedName = "PROGRAM COORDINATOR";

            var AcademicManager = new IdentityRole("AcademicManager");
            AcademicManager.NormalizedName = "ACADEMIC MANAGER";

            builder.Entity<IdentityRole>().HasData(Lecturer, ProgramCoordinator, AcademicManager);

        }
    }
}
