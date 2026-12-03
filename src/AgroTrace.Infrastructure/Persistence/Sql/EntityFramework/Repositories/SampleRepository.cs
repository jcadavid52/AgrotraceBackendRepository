using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Samples;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

// SAMPLE: adaptador EF de ISampleRepository. Eliminar junto con el feature de ejemplo.
public class SampleRepository : Repository<SampleItem, Guid>, ISampleRepository
{
    public SampleRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(item => item.Name == name, cancellationToken);
}
