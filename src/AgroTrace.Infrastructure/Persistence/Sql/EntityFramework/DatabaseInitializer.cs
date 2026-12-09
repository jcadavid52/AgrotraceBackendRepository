using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

public sealed class DatabaseInitializer : IDatabaseInitializer
{
    private readonly AgroTraceDbContext _context;
    private readonly PersistenceOptions _options;
    private readonly IReadOnlyCollection<IDataSeeder> _seeders;

    public DatabaseInitializer(AgroTraceDbContext context, PersistenceOptions options, IEnumerable<IDataSeeder> seeders)
    {
        _context = context;
        _options = options;
        _seeders = seeders.ToArray();
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_options.Provider == DatabaseProvider.SqlServer && _options.AutomaticMigrations)
        {
            await _context.Database.MigrateAsync(cancellationToken);
        }

        if (_options.AutomaticSeedData)
        {
            foreach (var seeder in _seeders)
            {
                await seeder.SeedAsync(cancellationToken);
            }
        }
    }
}

public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
