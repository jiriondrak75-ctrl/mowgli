using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Users;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly IUserService _users;

    public EditModel(IUserService users) => _users = users;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? Email { get; set; }
    public string? TempPassword { get; set; }

    public class InputModel
    {
        public int Id { get; set; }

        [Required, MinLength(2), MaxLength(50)]
        public string DisplayName { get; set; } = null!;

        [Required]
        public string Role { get; set; } = "ApiUser";

        public bool IsActive { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user == null) return NotFound();

        Email = user.Email;
        Input = new InputModel
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Role = user.Role,
            IsActive = user.IsActive
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var user = await _users.GetByIdAsync(Input.Id);
            Email = user?.Email;
            return Page();
        }

        await _users.UpdateAsync(new Core.Entities.User
        {
            Id = Input.Id,
            DisplayName = Input.DisplayName,
            Role = Input.Role,
            IsActive = Input.IsActive
        });

        return RedirectToPage("Index");
    }

    public async Task<IActionResult> OnPostResetPasswordAsync()
    {
        var user = await _users.GetByIdAsync(Input.Id);
        Email = user?.Email;

        TempPassword = await _users.ResetPasswordAsync(Input.Id);
        Input = new InputModel
        {
            Id = user!.Id,
            DisplayName = user.DisplayName,
            Role = user.Role,
            IsActive = user.IsActive
        };
        return Page();
    }
}
