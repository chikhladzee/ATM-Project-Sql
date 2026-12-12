using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class LoansModel : PageModel
{
    private readonly ILoanService _loanService;

    public LoansModel(ILoanService loanService)
    {
        _loanService = loanService;
    }

    public List<LoanRequestDto> LoanRequests { get; set; } = new List<LoanRequestDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int adminId))
            return Challenge();

        LoanRequests = await _loanService.GetAllRequestsAsync(adminId);

        return Page();
    }


    public async Task<IActionResult> OnPostApproveAsync(int loanRequestId)
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int adminId))
            return Challenge();

        try
        {
            await _loanService.ApproveLoanAsync(adminId, loanRequestId);

            TempData["SuccessMessage"] = "Loan request approved successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRejectAsync(int loanRequestId)
    {
        string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int adminId))
            return Challenge();

        try
        {
            await _loanService.RejectLoanAsync(adminId, loanRequestId);

            TempData["SuccessMessage"] = "Loan request rejected successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToPage();
    }
}