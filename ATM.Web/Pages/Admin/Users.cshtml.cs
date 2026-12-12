using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using ATM.Domain.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class UsersModel : PageModel
{
    private readonly IUserService _userService;

    public UsersModel(IUserService userService)
    {
        _userService = userService;
    }

    public List<UserDto> Users { get; set; } = new List<UserDto>();

    [BindProperty(SupportsGet = true)] public string SearchTerm { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)] public string RoleFilter { get; set; } = "All";

    public async Task<IActionResult> OnGetAsync()
    {
        string? userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out int adminId))
            return Challenge();

        Users = await _userService.GetAllUsersAsync(adminId);

        if (!string.IsNullOrWhiteSpace(SearchTerm))
            Users = Users
                .Where(user =>
                    user.Username.Contains(
                        SearchTerm,
                        StringComparison.OrdinalIgnoreCase) ||
                    user.FirstName.Contains(
                        SearchTerm,
                        StringComparison.OrdinalIgnoreCase) ||
                    user.LastName.Contains(
                        SearchTerm,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

        if (RoleFilter == "Admin")
            Users = Users
                .Where(user => user.Role == UserRole.Admin)
                .ToList();
        else if (RoleFilter == "Client")
            Users = Users
                .Where(user => user.Role == UserRole.Client)
                .ToList();

        return Page();
    }
}