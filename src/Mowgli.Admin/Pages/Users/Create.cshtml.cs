using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Mowgli.Core.Entities;
using Mowgli.Core.Interfaces;

namespace Mowgli.Admin.Pages.Users;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly IUserService _users;

    public CreateModel(IUserService users) => _users = users;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MinLength(2), MaxLength(50)]
        public string DisplayName { get; set; } = null!;

        [Required]
        public string Role { get; set; } = "ApiUser";

        [Required, MinLength(8)]
        public string Password { get; set; } = null!;

        [Required, Compare(nameof(Password), ErrorMessage = "Hesla se neshodují.")]
        public string ConfirmPassword { get; set; } = null!;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            var user = new User
            {
                Email = Input.Email,
                DisplayName = Input.DisplayName,
                Role = Input.Role
            };
            await _users.CreateAsync(user, Input.Password);
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
