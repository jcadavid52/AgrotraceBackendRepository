using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class ApplicationFertilizerRepository : Repository<ApplicationFertilizer, Guid>, IApplicationFertilizerRepository
    {
        public ApplicationFertilizerRepository(AgroTraceDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ApplicationFertilizer>> GetDateTimeFinishGracePeriodByPlotIdAsync(Guid plotId, CancellationToken cancellationToken = default)
        {
            var query = await Set.Where(af => af.PlotId == plotId)
                .ToListAsync(cancellationToken);
            return query;
        }
    }
}
