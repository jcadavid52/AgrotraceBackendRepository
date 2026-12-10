using AgroTrace.Application.Ports.In;

namespace AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer
{
    public sealed record CreateApplicationFertilizerResult(
        Guid Id,
        DateTimeOffset DateTimeStartApplyAt,
        DateTimeOffset DateTimeFinishGracePeriod,
        int DaysGracePeriod,
        decimal Dose);

    public sealed class CreateApplicationFertilizerCommand : ICommand<CreateApplicationFertilizerResult>
    {
        public Guid FertilizerProductId { get; init; }
        public decimal Dose { get; init; }
        public DateOnly DateApplyAt { get; init; }
        public TimeOnly TimeApplyAt { get; init; }
        public string? Observation { get; init; }
        public Guid PlotId { get; init; }
    }
}
