using AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework;

public sealed class DatabaseInitializer : IDatabaseInitializer
{
    private readonly AgroTraceDbContext _context;
    private readonly PersistenceOptions _options;
    private readonly IReadOnlyCollection<IDataSeeder> _seeders;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(AgroTraceDbContext context, PersistenceOptions options, IEnumerable<IDataSeeder> seeders, ILogger<DatabaseInitializer> logger)
    {
        _context = context;
        _options = options;
        _seeders = seeders.ToArray();
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_options.Provider == DatabaseProvider.SqlServer && _options.AutomaticMigrations)
        {
            try
            {
                await _context.Database.MigrateAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while applying migrations.");
                throw;
            }
        }

        if (_options.AutomaticSeedData)
        {
            try
            {
                foreach (var seeder in _seeders)
                {
                    await seeder.SeedAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding data.");
                throw;
            }

        }
    }
}

public interface IDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
