using AgroTrace.Application.Ports.In;

namespace AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection
{
    public sealed record RegisterHarvestCollectionResult(
        Guid Id,
        Guid HarvestOrderId,
        Guid OperatorId,
        DateTimeOffset DateTimeCollection,
        int QuantityCrates,
        decimal WeightKilograms,
        decimal CumulativeKilograms,
        int AcumulateCrates,
        decimal RemainingKilograms,
        decimal EstimatedGoalKilograms);

    public sealed class RegisterHarvestCollectionCommand : ICommand<RegisterHarvestCollectionResult>
    {
        public Guid HarvestOrderId { get; init; }
        public Guid OperatorId { get; init; }
        public int QuantityCrates { get; init; }
        public decimal WeightKilograms { get; init; }
        public DateOnly DateCollection { get; init; }
        public TimeOnly TimeCollection { get; init; }
    }
}
