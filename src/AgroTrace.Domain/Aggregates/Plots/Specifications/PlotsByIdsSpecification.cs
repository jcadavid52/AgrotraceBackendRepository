using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Specifications;

namespace AgroTrace.Domain.Aggregates.Plots.Specifications
{
    public sealed class PlotsByIdsSpecification : Specification<Plot>
    {
        public PlotsByIdsSpecification(IReadOnlyCollection<Guid> ids)
            : base(plot => ids.Contains(plot.Id))
        {
        }
    }
}
