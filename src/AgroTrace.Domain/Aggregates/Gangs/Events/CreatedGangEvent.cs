using AgroTrace.Domain.Common;

namespace AgroTrace.Domain.Aggregates.Gangs.Events
{
    public class CreatedGangEvent : DomainEvent
    {
        public CreatedGangEvent()
        {
        }

        public CreatedGangEvent(
            Guid aggregateId,
            IClock clock,
            string? correlationId,
            string code,
            string name,
            bool active,
            Guid supervisorId,
            Guid farmId)
            : base(aggregateId, clock, correlationId)
        {
            Code = code;
            Name = name;
            Active = active;
            SupervisorId = supervisorId;
            FarmId = farmId;
        }

        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public bool Active { get; init; }
        public Guid SupervisorId { get; init; }
        public Guid FarmId { get; init; }
    }
}
