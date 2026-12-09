using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class FarmDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly IClock _clock;
    private readonly ILogger<FarmDataSeeder> _logger;

    public FarmDataSeeder(AgroTraceDbContext context, IClock clock, ILogger<FarmDataSeeder> logger)
    {
        _context = context;
        _clock = clock;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Set<Farm>().AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Farms already seeded.");
            return;
        }

        var location = Location.Create(4.6097, -90.0, "Bogotá, Cundinamarca", 90);
        var farm = Farm.Create(Guid.NewGuid(), "Granja de ejemplo", location, "GR-EJEMPLO", _clock, null);
        _logger.LogInformation("Seeding farm id: {FarmId}", farm.Id);

        await _context.Set<Farm>().AddAsync(farm, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
