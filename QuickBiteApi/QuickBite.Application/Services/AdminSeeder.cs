using System.ComponentModel.DataAnnotations;
using System.Text;
using QuickBite.Application.Configuration;
using QuickBite.Application.Exceptions;
using QuickBite.Application.Interfaces;
using QuickBite.Domain.Entities;
using QuickBite.Domain.Enums;

namespace QuickBite.Application.Services;

public sealed class AdminSeeder(
    AdminSeedSettings settings,
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IAdminSeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(settings.FullName) ||
            string.IsNullOrWhiteSpace(settings.Email) ||
            string.IsNullOrWhiteSpace(settings.Password))
        {
            return;
        }

        var fullName = settings.FullName.Trim();
        var email = settings.Email.Trim();
        var password = settings.Password;

        if (fullName.Length > 150 || email.Length > 256 ||
            !new EmailAddressAttribute().IsValid(email) ||
            password.Length < 8 || Encoding.UTF8.GetByteCount(password) > 72)
        {
            throw new InvalidOperationException("Admin seed configuration is invalid. Check the configured name, email, and password requirements.");
        }

        var normalizedEmail = AuthService.NormalizeEmail(email);
        if (await userRepository.FindByEmailAsync(normalizedEmail, cancellationToken) is not null)
        {
            return;
        }

        var admin = new User
        {
            FullName = fullName,
            Email = normalizedEmail,
            PasswordHash = passwordHasher.HashPassword(password),
            Role = UserRole.Admin
        };

        await userRepository.AddAsync(admin, cancellationToken);
        try
        {
            await userRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateEmailException)
        {
            // Another application instance may have seeded the same account concurrently.
        }
    }
}
