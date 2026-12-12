using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages.Client;

[Authorize(Roles = "Client")]
public class TransactionsModel : PageModel
{
    private readonly ITransactionService _transactionService;

    public TransactionsModel(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public List<TransactionDto> Transactions { get; set; } = new List<TransactionDto>();

    public async Task<IActionResult> OnGetAsync()
    {
        string? userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int userId))
            return Challenge();

        Transactions = await _transactionService.GetHistoryAsync(userId);

        Transactions = Transactions
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        return Page();
    }
}