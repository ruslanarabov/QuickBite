using QuickBite.Domain.Entities;

namespace QuickBite.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
