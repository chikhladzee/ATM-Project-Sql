using System.Security.Claims;
using ATM.Application.Services.Interfaces;
using ATM.Domain.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATM.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class UserDetailsModel : PageModel
{
    private readonly IUserService _userService;

    public UserDetailsModel(IUserService userService)
    {
        _userService = userService;
    }

    public AdminUserDetailsDto UserDetails { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        string? adminIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(adminIdValue, out int adminId))
            return Challenge();

        UserDetails = await _userService.GetUserDetailsAsync(adminId, id);

        if (UserDetails == null)
            return NotFound();

        return Page();
    }
}