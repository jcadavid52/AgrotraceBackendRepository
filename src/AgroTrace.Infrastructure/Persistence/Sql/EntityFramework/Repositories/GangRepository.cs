using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Repositories;

namespace AgroTrace.Infrastructure.Persistence.Sql.EntityFramework.Repositories
{
    public class GangRepository : Repository<Gang, Guid>, IGangRepository
    {
        public GangRepository(AgroTraceDbContext context) : base(context)
        {
        }
    }
}
