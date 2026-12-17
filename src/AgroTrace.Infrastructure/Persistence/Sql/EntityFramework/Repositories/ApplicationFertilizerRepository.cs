using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class ApplicationFertilizerRepository : Repository<ApplicationFertilizer, Guid>, IApplicationFertilizerRepository
    {
        private readonly AgroTraceDbContext _context;
        private readonly IBusinessTimeZone _businessTimeZone;
        public ApplicationFertilizerRepository(
            AgroTraceDbContext context,
            IBusinessTimeZone businessTimeZone) : base(context)
        {
            _context = context;
            _businessTimeZone = businessTimeZone;
        }

        public async Task<RestrictiveInputDetailDto?> GetRestrictiveByPlotAsync(
            Guid plotId, DateOnly date, CancellationToken cancellationToken = default)
        {
            var limit = _businessTimeZone.ToDateTimeOffset(date, TimeOnly.MinValue);

            return await Set
                .AsNoTracking()
                .Where(a => a.PlotId == plotId
                         && a.DateTimeFinishGracePeriod >= limit)
                .OrderByDescending(a => a.DateTimeFinishGracePeriod)
                .Join(
                    _context.FertilizerProducts,
                    a => a.FertilizerProductId,
                    p => p.Id,
                    (a, p) => new RestrictiveInputDetailDto(
                        a.Id,
                        p.Name,
                        p.Type.ToString(),
                        a.DateTimeStartApplyAt,
                        a.DaysGracePeriod,
                        a.DateTimeFinishGracePeriod,
                        0))
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
