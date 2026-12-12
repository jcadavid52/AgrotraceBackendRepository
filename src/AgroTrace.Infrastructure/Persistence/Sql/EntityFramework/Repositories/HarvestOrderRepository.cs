using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Repositories;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class HarvestOrderRepository : Repository<HarvestOrder, Guid>, IHarvestOrderRepository
    {
        public HarvestOrderRepository(AgroTraceDbContext context) : base(context)
        {
        }
    }
}
