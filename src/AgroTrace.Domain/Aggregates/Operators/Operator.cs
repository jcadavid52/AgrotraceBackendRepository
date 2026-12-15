using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Operators
{
    public class Operator : AuditableAggregateRoot<Guid>
    {
        private Operator() { }
        private Operator(string name) : base(Guid.NewGuid())
        {
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("OPERATOR_NAME_REQUIRED", "El nombre del operario es requerido.");
            }

            Name = name;
            Active = true;
        }

        public static Operator Create(string name)
        {
            return new Operator(name);
        }

        internal void AssignGang(Gang gang)
        {
            if (!Active)
            {
                throw new BusinessRuleException("OPERATOR_INACTIVE", "No puede asignar una cuadrilla a un operador inactivo");
            }

            if (GangId.HasValue && GangId != gang.Id)
            {
                throw new BusinessRuleException("OPERATOR_ALREADY_ASSIGNED", "El operador ya está asignado a otra cuadrilla");
            }

            Gang = gang;
            GangId = gang.Id;
        }
        public string Name { get; private set; } = string.Empty;
        public bool Active { get; private set; }
        public Guid? GangId { get; private set; }
        public Gang? Gang { get; private set; }
    }
}
