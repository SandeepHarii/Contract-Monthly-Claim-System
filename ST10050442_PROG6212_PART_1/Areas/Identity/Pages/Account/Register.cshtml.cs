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
            public int StaffID { get; set; } // This will be auto-generated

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
            _logger.LogInformation("OnGetAsync called with returnUrl: {ReturnUrl}", returnUrl);
            Console.WriteLine("---");
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            _logger.LogDebug("External logins retrieved: {ExternalLoginsCount} items", ExternalLogins.Count);
            Console.WriteLine("***");
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            _logger.LogInformation("OnPostAsync called with returnUrl: {ReturnUrl}", returnUrl);
            Console.WriteLine("---");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            _logger.LogDebug("External logins retrieved: {ExternalLoginsCount} items", ExternalLogins.Count);
            Console.WriteLine("***");

            if (ModelState.IsValid)
            {
                _logger.LogDebug("Model state is valid. Retrieving next available StaffID.");
                Console.WriteLine("---");
                int newStaffID = await GetNextStaffIDAsync();
                _logger.LogInformation("New StaffID generated: {StaffID}", newStaffID);

                var user = new ApplicationUser
                {
                    StaffID = newStaffID, // Auto-generated StaffID
                    FirstName = Input.FirstName,
                    LastName = Input.LastName,
                    UserName = Input.EmailAddress,
                    PhoneNumber = Input.PhoneNumber,
                    Email = Input.EmailAddress,
                    NQFLevel = Input.NQFLevel,
                };

                var result = await _userManager.CreateAsync(user, Input.Password);
                _logger.LogInformation("User creation result: {Succeeded}", result.Succeeded);
                Console.WriteLine("***");

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new account with password.");
                    Console.WriteLine("---");

                    // Set User Role
                    await _userManager.AddToRoleAsync(user, "Lecturer");
                    _logger.LogInformation("Role 'Lecturer' assigned to user with StaffID: {StaffID}", user.StaffID);

                    // Insert lecturer details into the Lecturer table
                    await InsertLecturerIntoDatabase(user);
                    Console.WriteLine("***");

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
                    _logger.LogInformation("Email confirmation link sent to {Email}", Input.EmailAddress);
                    Console.WriteLine("---");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.EmailAddress, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        _logger.LogInformation("User signed in: {UserName}", user.UserName);
                        Console.WriteLine("***");
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    _logger.LogWarning("Error creating user: {Error}", error.Description);
                    Console.WriteLine("---");
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            _logger.LogWarning("Model state invalid, redisplaying the form.");
            Console.WriteLine("***");
            // If we got this far, something failed, redisplay form
            return Page();
        }

        private async Task<int> GetNextStaffIDAsync()
        {
            int nextStaffID = 1; // Default value if the table is empty
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection opened successfully for StaffID retrieval.");
                    Console.WriteLine("---");

                    string query = "SELECT ISNULL(MAX(StaffID), 0) + 1 FROM Lecturer";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        var result = await command.ExecuteScalarAsync();
                        nextStaffID = Convert.ToInt32(result);
                        _logger.LogDebug("Next StaffID fetched from database: {StaffID}", nextStaffID);
                        Console.WriteLine("***");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception while retrieving next StaffID: {Message}", ex.Message);
                Console.WriteLine("---");
            }

            return nextStaffID;
        }

        private async Task InsertLecturerIntoDatabase(ApplicationUser user)
        {
            string connectionString = "Data Source=.;Initial Catalog=CMCS_DB;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    _logger.LogInformation("Database connection opened successfully for inserting lecturer.");
                    Console.WriteLine("---");

                    string query = "INSERT INTO Lecturer (StaffID, firstName, lastName, phoneNumber, EmailAddress, nqfLevel, PasswordHash, ConfirmPassword) " +
                                   "VALUES (@StaffID, @FirstName, @LastName, @PhoneNumber, @EmailAddress, @NQFLevel, @PasswordHash, @ConfirmPassword)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StaffID", user.StaffID);
                        command.Parameters.AddWithValue("@FirstName", user.FirstName);
                        command.Parameters.AddWithValue("@LastName", user.LastName);
                        command.Parameters.AddWithValue("@PhoneNumber", user.PhoneNumber);
                        command.Parameters.AddWithValue("@EmailAddress", user.Email);
                        command.Parameters.AddWithValue("@NQFLevel", user.NQFLevel);
                        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                        command.Parameters.AddWithValue("@ConfirmPassword", Input.ConfirmPassword);

                        await command.ExecuteNonQueryAsync();
                        _logger.LogInformation("Lecturer details inserted into the database successfully for StaffID: {StaffID}", user.StaffID);
                        Console.WriteLine("***");
                    }
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError("SQL Exception while inserting lecturer into database: {Message}", ex.Message);
                Console.WriteLine("---");
            }
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!(_userStore is IUserEmailStore<ApplicationUser> emailStore))
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return emailStore;
        }

    }
}
