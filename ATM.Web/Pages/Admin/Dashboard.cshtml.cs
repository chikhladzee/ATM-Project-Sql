using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Roles = "Admin")]
public class AdminDashboardModel : PageModel
{
    private readonly IAdminDashboardService _adminDashboardService;

    public AdminDashboardModel(
        IAdminDashboardService adminDashboardService)
    {
        _adminDashboardService = adminDashboardService;
    }

    public AdminDashboardDto Dashboard { get; set; } = null!;

    public async Task OnGetAsync()
    {
        Dashboard = await _adminDashboardService.GetDashboardAsync();
    }
}