using AgroTrace.Domain.Aggregates.Gangs.Events;
using AgroTrace.Domain.Aggregates.Operators;
using AgroTrace.Domain.Aggregates.Supervisors;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Gangs
{
    public class Gang : AuditableAggregateRoot<Guid>
    {
        private readonly List<Operator> _operators = new();

        private Gang() { }

        private Gang(string code, string name, Supervisor supervisor, Guid farmId) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new BusinessRuleException("GANG_CODE_REQUIRED", "El código de la cuadrilla es requerido.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("GANG_NAME_REQUIRED", "El nombre de la cuadrilla es requerido.");
            }

            if (supervisor is null)
            {
                throw new BusinessRuleException("GANG_SUPERVISOR_REQUIRED", "El supervisor de la cuadrilla es requerido.");
            }

            if (!supervisor.Active)
            {
                throw new BusinessRuleException("SUPERVISOR_INACTIVE", "No puede asignarse un supervisor inactivo a la cuadrilla.");
            }

            if (farmId == Guid.Empty)
            {
                throw new BusinessRuleException("GANG_FARM_REQUIRED", "El id de la finca es requerido.");
            }

            Code = code.Trim();
            Name = name.Trim();
            Active = true;
            FarmId = farmId;
            Supervisor = supervisor;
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
                gang.Code,
                gang.Name,
                gang.Active,
                gang.Supervisor.Id,
                gang.FarmId));
            return gang;
        }

        public void AddOperator(Operator operatorItem)
        {
            if (!Active)
                throw new BusinessRuleException("GANG_INACTIVE", "La cuadrilla está inactiva.");

            if (operatorItem is null)
                throw new BusinessRuleException("OPERATOR_REQUIRED", "El operario es requerido.");

            if (!operatorItem.Active)
                throw new BusinessRuleException("OPERATOR_INACTIVE", "El operario está inactivo.");

            if (_operators.Any(o => o.Id == operatorItem.Id))
                throw new BusinessRuleException("OPERATOR_ALREADY_ASSIGNED", "El operario ya pertenece a esta cuadrilla.");

            _operators.Add(operatorItem);
        }

        public void RemoveOperator(Guid operatorId)
        {
            var operatorItem = _operators.FirstOrDefault(o => o.Id == operatorId)
                ?? throw new BusinessRuleException("OPERATOR_NOT_ASSIGNED", "El operario no pertenece a esta cuadrilla.");

            _operators.Remove(operatorItem);
        }

        public void ChangeSupervisor(Supervisor supervisor)
        {
            if (!Active)
                throw new BusinessRuleException("GANG_INACTIVE", "La cuadrilla está inactiva.");

            if (supervisor is null)
                throw new BusinessRuleException("GANG_SUPERVISOR_REQUIRED", "El supervisor de la cuadrilla es requerido.");

            if (!supervisor.Active)
                throw new BusinessRuleException("SUPERVISOR_INACTIVE", "No puede asignarse un supervisor inactivo a la cuadrilla.");

            Supervisor = supervisor;
        }

        public void Deactivate()
        {
            if (_operators.Any(o => o.Active))
                throw new BusinessRuleException("GANG_HAS_ACTIVE_OPERATORS", "No puede desactivarse una cuadrilla con operarios activos.");

            Active = false;
        }

        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public bool Active { get; private set; }
        public Guid FarmId { get; private set; }

        // Entidades del agregado (no tienen repositorio propio).
        public Supervisor Supervisor { get; private set; } = default!;
        public Guid SupervisorId => Supervisor.Id;

        public IReadOnlyCollection<Operator> Operators => _operators.AsReadOnly();
        public IReadOnlyCollection<Guid> OperatorIds => _operators.Select(o => o.Id).ToList().AsReadOnly();
    }
}
