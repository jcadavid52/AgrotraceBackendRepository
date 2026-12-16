using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class ApplicationFertilizerRepository : Repository<ApplicationFertilizer, Guid>, IApplicationFertilizerRepository
    {
        private readonly AgroTraceDbContext _context;
        public ApplicationFertilizerRepository(AgroTraceDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<RestrictiveInputDetailDto?> GetRestrictiveByPlotAsync(
            Guid plotId, DateOnly date, CancellationToken cancellationToken = default)
        {
            var limit = date.ToDateTime(TimeOnly.MinValue);

            return await Set
                .AsNoTracking()
                .Where(a => a.PlotId == plotId
                         && a.DateTimeFinishGracePeriod.DateTime >= limit)
                .OrderByDescending(a => a.DateTimeFinishGracePeriod)
                .Join(
                    _context.FertilizerProducts,
                    a => a.FertilizerProductId,
                    p => p.Id,
                    (a, p) => new RestrictiveInputDetailDto(
                        a.Id,
                        p.Name,
                        p.Type,
                        a.DateTimeStartApplyAt,
                        a.DaysGracePeriod,
                        a.DateTimeFinishGracePeriod,
                        0))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
