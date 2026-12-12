using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages.Client;

[Authorize(Roles = "Client")]
public class LoansModel : PageModel
{
    private readonly ILoanService _loanService;

    public LoansModel(ILoanService loanService)
    {
        _loanService = loanService;
    }

    [BindProperty] public decimal Amount { get; set; }

    public List<LoanRequestDto> LoanRequests { get; set; } = new List<LoanRequestDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Challenge();

        LoanRequests = await _loanService.GetMyRequestsAsync(userId);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Challenge();

        try
        {
            await _loanService.RequestLoanAsync(userId, Amount);

            TempData["SuccessMessage"] = "Loan request submitted successfully.";

            return RedirectToPage();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Amount), ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        LoanRequests = await _loanService.GetMyRequestsAsync(userId);

        return Page();
    }
}