using System.ComponentModel.DataAnnotations;

namespace Mowgli.Core.DTOs.Auth;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required, MinLength(8)]
    public string Password { get; set; } = null!;

    [Required, MinLength(2), MaxLength(50)]
    public string DisplayName { get; set; } = null!;
}
