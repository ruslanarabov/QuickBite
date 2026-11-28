namespace QuickBite.Application.DTOs.Auth;

public sealed class AuthResponse
{
    public Guid UserId { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Role { get; init; } = string.Empty;

    public string AccessToken { get; init; } = string.Empty;

    public DateTime ExpiresAt { get; init; }
}
