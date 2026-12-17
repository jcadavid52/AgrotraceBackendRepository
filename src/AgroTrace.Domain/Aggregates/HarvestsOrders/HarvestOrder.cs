using AgroTrace.Domain.Aggregates.HarvestsOrders.Events;
using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.HarvestsOrders
{
    public class HarvestOrder : AuditableAggregateRoot<Guid>
    {
        private HarvestOrder()
        {
        }

        private HarvestOrder(
            DateTimeOffset dateTimeStart,
            decimal estimatedGoalKilograms,
            string? observations,
            CutType cutType,
            Guid plotId,
            Guid gangId) : base(Guid.NewGuid())
        {
            DateTimeStart = dateTimeStart;
            EstimatedGoalKilograms = estimatedGoalKilograms;
            Observations = observations;
            CutType = cutType;
            PlotId = plotId;
            GangId = gangId;
        }

        public static HarvestOrder Create(
            DateOnly dateStart,
            TimeOnly timeStart,
            decimal estimatedGoalKilograms,
            string? observations,
            Guid plotId,
            Guid gangId,
            CutType cutType,
            IClock clock,
            IBusinessTimeZone businessTimeZone,
            string? correlationId)
        {
            var dateTimeStart = businessTimeZone.ToDateTimeOffset(dateStart, timeStart);
            var harvestOrder = new HarvestOrder(
                dateTimeStart,
                estimatedGoalKilograms,
                observations,
                cutType,
                plotId,
                gangId);

            harvestOrder.Raise(new CreatedHarvestOrderEvent(
                harvestOrder.Id,
                clock,
                correlationId,
                dateTimeStart,
                estimatedGoalKilograms,
                observations,
                cutType,
                plotId,
                gangId));
            return harvestOrder;
        }

        public DateTimeOffset DateTimeStart { get; private set; }
        public decimal? CumulativeKilograms { get; private set; }
        public decimal EstimatedGoalKilograms { get; private set; }
        public string? Observations { get; private set; }
        public CutType CutType { get; private set; }
        public Guid PlotId { get; private set; }
        public Guid GangId { get; private set; }
    }
}
