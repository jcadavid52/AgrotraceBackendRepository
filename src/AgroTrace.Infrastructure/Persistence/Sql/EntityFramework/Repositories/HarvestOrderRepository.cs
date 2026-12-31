using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class HarvestOrderRepository : Repository<HarvestOrder, Guid>, IHarvestOrderRepository
    {
        private readonly AgroTraceDbContext _context;

        public HarvestOrderRepository(AgroTraceDbContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<HarvestOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await Set
                .Include(order => order.HarvestCollections)
                .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyCollection<HarvestOrder>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
        {
            return await Set
                .AsNoTracking()
                .Include(order => order.HarvestCollections)
                .Where(ho => ids.Contains(ho.Id))
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<CropVarietyType>> GetVarietyTypesByHarvestOrderIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
        {
            var types = await (
                from ho in Set.AsNoTracking()
                join p in _context.Plots.AsNoTracking()
                    on ho.PlotId equals p.Id
                join cv in _context.CropVarieties.AsNoTracking()
                    on p.CropVarietyId equals cv.Id
                where ids.Contains(ho.Id)
                select cv.Type)
                .Distinct()
                .ToListAsync(cancellationToken);

            return types;
        }
    }
}
