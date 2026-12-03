using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class FarmDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly IClock _clock;

    public FarmDataSeeder(AgroTraceDbContext context, IClock clock)
    {
        _context = context;
        _clock = clock;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Set<Farm>().AnyAsync(cancellationToken))
        {
            return;
        }

        var location = Location.Create(4.6097, -90.0, "Bogotá, Cundinamarca", 90);
        var farm = Farm.Create(Guid.NewGuid(), "Granja de ejemplo", location, "GR-EJEMPLO", _clock, null);

        await _context.Set<Farm>().AddAsync(farm, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
