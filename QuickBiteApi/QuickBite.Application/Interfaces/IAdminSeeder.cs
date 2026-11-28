namespace QuickBite.Application.Interfaces;

public interface IAdminSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
