using ATM.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages;

[AllowAnonymous]
public class ResetPasswordModel : PageModel
{
    private readonly IPasswordRecoveryService _passwordRecoveryService;

    public ResetPasswordModel(
        IPasswordRecoveryService passwordRecoveryService)
    {
        _passwordRecoveryService = passwordRecoveryService;
    }

    [BindProperty] public string Username { get; set; } = string.Empty;

    [BindProperty] public string Code { get; set; } = string.Empty;

    [BindProperty] public string NewPassword { get; set; } = string.Empty;

    [BindProperty] public string ConfirmPassword { get; set; } = string.Empty;

    public void OnGet(string? username)
    {
        Username = username ?? string.Empty;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Code) ||
            string.IsNullOrWhiteSpace(NewPassword) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            ModelState.AddModelError(
                string.Empty,
                "All fields are required."
            );

            return Page();
        }

        if (NewPassword != ConfirmPassword)
        {
            ModelState.AddModelError(
                nameof(ConfirmPassword),
                "Passwords do not match."
            );

            return Page();
        }

        bool isResetSuccessful =
            await _passwordRecoveryService.ResetPasswordAsync(
                Username,
                Code,
                NewPassword
            );

        if (!isResetSuccessful)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid or expired recovery code."
            );

            return Page();
        }

        TempData["SuccessMessage"] =
            "Your password has been reset successfully. You can now log in.";

        return RedirectToPage("/Login");
    }
}