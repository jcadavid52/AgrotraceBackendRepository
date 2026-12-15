using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.Gangs.Events;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Aggregates.Operators;
using AgroTrace.Domain.Aggregates.Supervisors;

namespace AgroTrace.Domain.Aggregates.Gangs
{
    public class Gang : AuditableAggregateRoot<Guid>
    {
        private Gang() { }
        private Gang(string code, string name, Supervisor supervisor, Guid farmId) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new BusinessRuleException("GANG_CODE_REQUIRED", "El código de la cuadrilla es requerido.");
            }

            if(string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("GANG_NAME_REQUIRED", "El nombre de la cuadrilla es requerido.");
            }

            if (supervisor == null)
            {
                throw new BusinessRuleException("GANG_SUPERVISOR_REQUIRED", "El supervisor de la cuadrilla es requerido.");
            }

            if(farmId == default)
            {
                throw new BusinessRuleException("GANG_FARM_REQUIRED", "El id de la finca es requerido.");
            }

            Code = code;
            Name = name;
            Active = true;
            FarmId = farmId;
            Supervisor = supervisor;
            SupervisorId = supervisor.Id;
            supervisor.AssignGang(this);
        }

        public static Gang Create(
            string code,
            string name,
            Supervisor supervisor,
            Guid farmId,
            IClock clock,
            string? correlationId)
        {
            var gang = new Gang(code, name, supervisor, farmId);
            gang.Raise(new CreatedGangEvent(
                gang.Id,
                clock,
                correlationId,
                code,
                name,
                gang.Active,
                supervisor.Id,
                farmId
            ));
            return gang;
        }

        public void AgregarOperario(Operator operatorItem)
        {
            if (!Active)
            {
                throw new BusinessRuleException("GANG_INACTIVE", "La cuadrilla está inactiva.");
            }

            if (!operatorItem.Active)
            {
                throw new BusinessRuleException("OPERATOR_INACTIVE", "El operario está inactivo.");
            }

            if (_operators.Any(o => o.Id == operatorItem.Id))
            {
                throw new BusinessRuleException("OPERATOR_ALREADY_ASSIGNED", "El operario ya pertenece a esta cuadrilla.");
            }

            operatorItem.AssignGang(this);
            _operators.Add(operatorItem);
        }

        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public bool Active { get; private set; }
        public Guid SupervisorId { get; private set; }
        public Supervisor Supervisor { get; private set; } = default!;
        public Guid FarmId { get; private set; }
        public Farm Farm { get; private set; } = default!;

        private readonly List<Operator> _operators = new();
        public IReadOnlyCollection<Operator> Operators => _operators.AsReadOnly();

        private readonly List<HarvestOrder> _harvestOrders = new();
        public IReadOnlyCollection<HarvestOrder> HarvestOrders => _harvestOrders.AsReadOnly();
    }
}
