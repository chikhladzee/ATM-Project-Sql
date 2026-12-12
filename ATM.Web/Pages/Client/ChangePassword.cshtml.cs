using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages.Client;

[Authorize(Roles = "Client")]
public class ChangePasswordModel : PageModel
{
    private readonly IUserService _userService;

    public ChangePasswordModel(IUserService userService)
    {
        _userService = userService;
    }

    [BindProperty] public string CurrentPassword { get; set; } = string.Empty;

    [BindProperty] public string NewPassword { get; set; } = string.Empty;

    [BindProperty] public string ConfirmPassword { get; set; } = string.Empty;

    public async Task<IActionResult> OnPostAsync()
    {
        string? userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Challenge();

        if (string.IsNullOrWhiteSpace(CurrentPassword) ||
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

        if (CurrentPassword == NewPassword)
        {
            ModelState.AddModelError(
                nameof(NewPassword),
                "New password must be different from current password."
            );

            return Page();
        }

        bool isChanged = await _userService.ChangePasswordAsync(
            userId,
            CurrentPassword,
            NewPassword
        );

        if (!isChanged)
        {
            ModelState.AddModelError(
                string.Empty,
                "Current password is incorrect."
            );

            return Page();
        }

        TempData["SuccessMessage"] =
            "Your password has been changed successfully.";

        return RedirectToPage("/Client/Dashboard");
    }
}