namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public interface IDataSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
