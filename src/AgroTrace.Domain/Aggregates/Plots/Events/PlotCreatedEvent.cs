using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.Plots.Events
{
    public class PlotCreatedEvent : DomainEvent
    {
        public PlotCreatedEvent()
        {
        }

        public PlotCreatedEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId,
            string code,
            OperativeStatus operativeStatus,
            decimal hectares,
            Guid farmId,
            Guid cropVarietyId) : base(aggregateId, clock, correlationId)
        {
            Code = code;
            OperativeStatus = operativeStatus;
            Hectares = hectares;
            FarmId = farmId;
            CropVarietyId = cropVarietyId;
        }

        public string Code { get; init; } = string.Empty;
        public OperativeStatus OperativeStatus { get; init; }
        public decimal Hectares { get; init; }
        public Guid FarmId { get; init; }
        public Guid CropVarietyId { get; init; }
    }
}
