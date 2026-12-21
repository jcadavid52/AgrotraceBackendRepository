using AgroTrace.Domain.Aggregates.Drivers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class DriverDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly ILogger<DriverDataSeeder> _logger;

    public DriverDataSeeder(AgroTraceDbContext context, ILogger<DriverDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Drivers.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Drivers already seeded.");
            return;
        }

        var drivers = new[]
        {
            Driver.Create("Juan Pérez"),
            Driver.Create("Ana López"),
            Driver.Create("Carlos Ruiz")
        };

        foreach (var driver in drivers)
        {
            _logger.LogInformation("Seeding driver: {DriverName}", driver.Name);
        }

        await _context.Drivers.AddRangeAsync(drivers, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
