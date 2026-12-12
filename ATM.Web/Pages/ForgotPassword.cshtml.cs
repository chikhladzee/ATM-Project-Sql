using ATM.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages;

[AllowAnonymous]
public class ForgotPasswordModel : PageModel
{
    private readonly IPasswordRecoveryService _passwordRecoveryService;

    public ForgotPasswordModel(
        IPasswordRecoveryService passwordRecoveryService)
    {
        _passwordRecoveryService = passwordRecoveryService;
    }

    [BindProperty] public string Username { get; set; } = string.Empty;

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            ModelState.AddModelError(
                nameof(Username),
                "Username is required."
            );

            return Page();
        }

        await _passwordRecoveryService.SendRecoveryCodeAsync(Username);

        TempData["RecoveryMessage"] =
            "If the account exists, a recovery code has been generated. Check the server console.";

        return RedirectToPage("/ResetPassword", new { username = Username });
    }
}