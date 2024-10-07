// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using System.Data.SqlClient;
using ST10050442_PROG6212_PART_1.Models;

namespace ST10050442_PROG6212_PART_1.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public class InputModel
        {
            [Required]
            public int StaffID { get; set; }

            [Required]
            public string FirstName { get; set; }

            [Required]
            public string LastName { get; set; }

            [Required]
            public string PhoneNumber { get; set; }

            [Required]
            [EmailAddress]
            [Display(Name = "EmailAddress")]
            public string EmailAddress { get; set; }

            [Required]
            public int NQFLevel { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    StaffID = Input.StaffID,
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    UserName = Input.EmailAddress,
                    PhoneNumber = Input.PhoneNumber,
                    Email = Input.EmailAddress,
                    NQFLevel = Input.NQFLevel,
                };

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");

                    // Set User Role
                    await _userManager.AddToRoleAsync(user, "Lecturer");

                    // Insert lecturer details into the Lecturer table
                    await InsertLecturerIntoDatabase();

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    await _emailSender.SendEmailAsync(Input.EmailAddress, "Confirm your email",
                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.EmailAddress, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }

        private async Task InsertLecturerIntoDatabase()
        {
            // SQL connection string
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Check the connection
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    Console.WriteLine("Connection successful.");
                }
                else
                {
                    Console.WriteLine("Failed to connect.");
                }

                // SQL insert query
                string sql = "INSERT INTO Lecturer (FirstName, LastName, PhoneNumber, EmailAddress, NQFLevel, PasswordHash, ConfirmPassword) " +
                             "VALUES (@FirstName, @LastName, @PhoneNumber, @EmailAddress, @NQFLevel, @PasswordHash, @ConfirmPassword)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    // Add parameters to avoid SQL injection
                    command.Parameters.AddWithValue("@FirstName", Input.FirstName);
                    command.Parameters.AddWithValue("@LastName", Input.LastName);
                    command.Parameters.AddWithValue("@PhoneNumber", Input.PhoneNumber);
                    command.Parameters.AddWithValue("@EmailAddress", Input.EmailAddress);
                    command.Parameters.AddWithValue("@NQFLevel", Input.NQFLevel);
                    command.Parameters.AddWithValue("@PasswordHash", HashPassword(Input.Password));
                    command.Parameters.AddWithValue("@ConfirmPassword", HashPassword(Input.ConfirmPassword));

                    Console.WriteLine();
                    Console.WriteLine("**********************************************************************************************");
                    Console.WriteLine("SQL query: " + sql);
                    // Debug output of parameters
                    Console.WriteLine($"Inserting: {Input.FirstName}, {Input.LastName}, {Input.PhoneNumber}, {Input.EmailAddress}, {Input.NQFLevel}, {Input.Password}, {Input.ConfirmPassword}");

                    Console.WriteLine("**********************************************************************************************");
                    Console.WriteLine();

                    // Execute SQL insert command
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    // Check if any rows were inserted
                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("User registered successfully.");
                    }
                    else
                    {
                        Console.WriteLine("No rows were inserted.");
                    }
                }
            }
        }

        // Dummy password hashing method for demonstration
        private string HashPassword(string password)
        {
            // Implement actual password hashing here
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }

        public string ErrorMessage { get; set; } = "";
        public string SuccessMessage { get; set; } = "";
    }
}
