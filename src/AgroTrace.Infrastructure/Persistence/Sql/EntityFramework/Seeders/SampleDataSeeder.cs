using AgroTrace.Domain.Common;
using AgroTrace.Domain.Samples;
using Microsoft.EntityFrameworkCore;

// SAMPLE: seeder de ejemplo. Eliminar junto con el feature de ejemplo.
namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Seeders;

public sealed class SampleDataSeeder : IDataSeeder
{
    private readonly AgroTraceDbContext _context;
    private readonly IClock _clock;

    public SampleDataSeeder(AgroTraceDbContext context, IClock clock)
    {
        _context = context;
        _clock = clock;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _context.Set<SampleItem>().AnyAsync(cancellationToken))
        {
            return;
        }

        await _context.Set<SampleItem>().AddAsync(SampleItem.Create("Elemento de ejemplo", _clock), cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
