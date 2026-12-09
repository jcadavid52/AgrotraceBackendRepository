using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories;

public class FarmRepository : Repository<Farm, Guid>, IFarmRepository
{
    public FarmRepository(AgroTraceDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsWithNameAndCodeAsync(string name, string code, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(farm => farm.Name == name && farm.Code == code, cancellationToken);
}
