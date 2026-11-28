using System.ComponentModel.DataAnnotations;
using System.Text;
using QuickBite.Application.Configuration;
using QuickBite.Application.DTOs.Auth;
using QuickBite.Application.Exceptions;
using QuickBite.Application.Interfaces;
using QuickBite.Domain.Entities;
using QuickBite.Domain.Enums;

namespace QuickBite.Application.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    AuthTokenSettings tokenSettings) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        ValidateRegistration(request);

        var normalizedEmail = NormalizeEmail(request.Email);
        if (await userRepository.FindByEmailAsync(normalizedEmail) is not null)
        {
            throw new DuplicateEmailException();
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.HashPassword(request.Password),
            Role = UserRole.Customer
        };

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            request.Email.Length > 256 ||
            !new EmailAddressAttribute().IsValid(request.Email.Trim()) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new InvalidCredentialsException();
        }

        var user = await userRepository.FindByEmailAsync(NormalizeEmail(request.Email));
        if (user is null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(tokenSettings.ExpirationMinutes);

        return new AuthResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            AccessToken = jwtTokenService.GenerateToken(user),
            ExpiresAt = expiresAt
        };
    }

    private static void ValidateRegistration(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length > 150)
        {
            throw new ValidationException("Full name is required and must be at most 150 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.Email) ||
            request.Email.Trim().Length > 256 ||
            !new EmailAddressAttribute().IsValid(request.Email.Trim()))
        {
            throw new ValidationException("A valid email address is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) ||
            request.Password.Length < 8 ||
            Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            throw new ValidationException("Password must be at least 8 characters and no more than 72 UTF-8 bytes.");
        }
    }

    internal static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
