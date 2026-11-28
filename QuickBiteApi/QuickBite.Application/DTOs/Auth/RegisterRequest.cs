using System.ComponentModel.DataAnnotations;

namespace QuickBite.Application.DTOs.Auth;

public sealed class RegisterRequest
{
    [Required]
    [StringLength(150)]
    public string FullName { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [StringLength(72, MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}
