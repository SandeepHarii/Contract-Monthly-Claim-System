using Microsoft.EntityFrameworkCore;
using ST10050442_PROG6212_PART_1.Services;
using Microsoft.AspNetCore.Identity;
using ST10050442_PROG6212_PART_1.Models;

namespace ST10050442_PROG6212_PART_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true; // Make the session cookie essential
            });

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            {
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionString);
            });

            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            // Configure application cookie settings for logout on browser close
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true; // Make the cookie essential
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Expiration for session
                options.SlidingExpiration = false; // Do not reset the expiration on each request
                options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax; // Adjust as needed
                options.Cookie.MaxAge = null; // Ensures the cookie is a session cookie
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession(); // Enable session middleware

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
