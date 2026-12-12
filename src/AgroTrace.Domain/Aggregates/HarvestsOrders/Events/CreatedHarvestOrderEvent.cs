using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.HarvestsOrders.Events
{
    public class CreatedHarvestOrderEvent : DomainEvent
    {
        public CreatedHarvestOrderEvent()
        {  
        }

        public CreatedHarvestOrderEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId,
            DateTimeOffset dateTimeStart,
            decimal estimatedGoalKilograms,
            string? observations,
            CutType cutType,
            Guid plotId,
            Guid gangId) : base(aggregateId, clock, correlationId)
        {
            DateTimeStart = dateTimeStart;
            EstimatedGoalKilograms = estimatedGoalKilograms;
            Observations = observations;
            CutType = cutType;
            PlotId = plotId;
            GangId = gangId;
        }

        public DateTimeOffset DateTimeStart { get; init; }
        public decimal EstimatedGoalKilograms { get; init; }
        public string? Observations { get; init; }
        public CutType CutType { get; init; }
        public Guid PlotId { get; init; }
        public Guid GangId { get; init; }
    }
}
