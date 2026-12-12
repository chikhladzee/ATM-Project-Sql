using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Client")]
public class WithdrawalModel : PageModel
{
    private readonly IAccountService _accountService;

    public WithdrawalModel(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [BindProperty] public decimal Amount { get; set; }

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        string? userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out int userId))
            return Challenge();

        try
        {
            await _accountService.WithdrawAsync(userId, Amount);

            TempData["SuccessMessage"] =
                "Money withdrawn successfully.";

            return RedirectToPage("/Client/Dashboard");
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}