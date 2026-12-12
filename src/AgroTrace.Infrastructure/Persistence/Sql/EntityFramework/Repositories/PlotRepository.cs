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

        public async Task<Plot?> GetByIdWithApplicationFertilizersAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Set
                .Include(plot => plot.ApplicationFertilizers)
                .ThenInclude(applicationFertilizer => applicationFertilizer.FertilizerProduct)
                .FirstOrDefaultAsync(plot => plot.Id == id, cancellationToken);
        }
    }
}
