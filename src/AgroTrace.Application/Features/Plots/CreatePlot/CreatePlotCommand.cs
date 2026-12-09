using AgroTrace.Application.Ports.In;
using AgroTrace.Domain.Aggregates.Plots;

namespace AgroTrace.Application.Features.Plots.CreatePlot
{
    public sealed record CreatePlotResult(
        Guid Id,
        OperativeStatus OperativeStatus,
        string Code,
        Guid CropVarietyId,
        decimal Hectares,
        Guid FarmId);
    public sealed class CreatePlotCommand : ICommand<CreatePlotResult>
    {
        public string Code { get; init; } = string.Empty;
        public Guid CropVarietyId { get; init; }
        public Guid FarmId { get; init; }
        public decimal Hectares { get; init; }
    }
}
