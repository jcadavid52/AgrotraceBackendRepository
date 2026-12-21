using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class PlotRepository : Repository<Plot, Guid>, IPlotRepository
    {
        public PlotRepository(AgroTraceDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsWithCodeAsync(string code, CancellationToken cancellationToken = default) =>
            await Set.AnyAsync(plot => plot.Code == code, cancellationToken);

        public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            await Set.AnyAsync(plot => plot.Id == id, cancellationToken);

        public async Task<IReadOnlyCollection<Guid>> GetIdsFarmByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
        {
            return await Set
               .AsNoTracking()
               .Where(gang => ids.Contains(gang.Id))
               .Select(gang => gang.FarmId)
               .Distinct()
               .ToListAsync(cancellationToken);
        }
    }
}
