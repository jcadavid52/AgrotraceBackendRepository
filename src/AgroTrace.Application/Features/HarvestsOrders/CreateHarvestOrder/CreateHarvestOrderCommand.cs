using AgroTrace.Application.Ports.In;
using AgroTrace.Domain.Aggregates.HarvestsOrders;

namespace AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder
{
    public sealed record CreateHarvestOrderResult(
        Guid Id,
        DateTimeOffset DateTimeStart,
        decimal EstimatedGoalKilograms,
        string? Observations,
        CutType CutType,
        Guid PlotId,
        Guid GangId);

    public sealed class CreateHarvestOrderCommand : ICommand<CreateHarvestOrderResult>
    {
        public DateOnly DateStart { get; init; }
        public TimeOnly TimeStart { get; init; }
        public decimal EstimatedGoalKilograms { get; init; }
        public string? Observations { get; init; }
        public CutType CutType { get; init; }
        public Guid PlotId { get; init; }
        public Guid GangId { get; init; }
    }
}
