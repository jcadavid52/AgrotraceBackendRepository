using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public class FarmRepository : Repository<Farm, Guid>, IFarmRepository
{
    public FarmRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsWithNameAndCodeAsync(string name, string code, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(farm => farm.Name == name && farm.Code == code, cancellationToken);

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await Set.AnyAsync(farm => farm.Id == id, cancellationToken);
}
