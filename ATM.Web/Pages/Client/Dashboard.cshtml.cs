using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Client")]
public class ClientDashboardModel : PageModel
{
    private readonly IClientDashboardService _clientDashboardService;

    public ClientDashboardModel(
        IClientDashboardService clientDashboardService)
    {
        _clientDashboardService = clientDashboardService;
    }

    public ClientDashboardDto Dashboard { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null) return Challenge();

        Dashboard = await _clientDashboardService.GetDashboardAsync(
            int.Parse(userId)
        );

        return Page();
    }
}