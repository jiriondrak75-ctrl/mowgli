using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.DTOs.Users;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Users;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly IUserService _users;

    public IndexModel(IUserService users) => _users = users;

    public IEnumerable<UserListItem> Users { get; set; } = [];
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; } = 1;
    public string? Search { get; set; }

    public async Task OnGetAsync([FromQuery] int page = 1, [FromQuery] string? search = null)
    {
        CurrentPage = page;
        Search = search;
        var (items, total) = await _users.GetAllAsync(page, 10, search);
        Users = items;
        TotalPages = (int)Math.Ceiling(total / 10.0);
    }

    public async Task<IActionResult> OnPostToggleActiveAsync([FromBody] ToggleActiveRequest req)
    {
        await _users.SetActiveAsync(req.Id, req.Active);
        return new OkResult();
    }

    public async Task<IActionResult> OnPostResetPasswordAsync([FromBody] ResetPasswordRequest req)
    {
        var temp = await _users.ResetPasswordAsync(req.Id);
        return new JsonResult(new { password = temp });
    }
}

public record ToggleActiveRequest(int Id, bool Active);
public record ResetPasswordRequest(int Id);
