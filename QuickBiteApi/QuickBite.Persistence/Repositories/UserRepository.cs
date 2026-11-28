using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuickBite.Application.Exceptions;
using QuickBite.Application.Interfaces;
using QuickBite.Domain.Entities;
using QuickBite.Persistence.Context;

namespace QuickBite.Persistence.Repositories;

public sealed class UserRepository(QuickBiteDbContext dbContext) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        dbContext.Users.AsNoTracking()
            .SingleOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await dbContext.Users.AddAsync(user, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when
            (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_Users_Email"
            })
        {
            throw new DuplicateEmailException();
        }
    }
}
