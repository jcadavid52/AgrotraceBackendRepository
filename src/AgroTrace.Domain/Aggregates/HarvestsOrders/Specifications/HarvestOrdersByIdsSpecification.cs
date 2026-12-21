using System.Linq.Expressions;
using AgroTrace.Domain.Specifications;

namespace AgroTrace.Domain.Aggregates.HarvestsOrders.Specifications
{
    public sealed class HarvestOrdersByIdsSpecification : Specification<HarvestOrder>
    {
        public HarvestOrdersByIdsSpecification(IReadOnlyCollection<Guid> ids)
            : base(order => ids.Contains(order.Id))
        {
            Includes = new Expression<Func<HarvestOrder, object>>[]
            {
                order => order.HarvestCollections
            };
        }
    }
}
