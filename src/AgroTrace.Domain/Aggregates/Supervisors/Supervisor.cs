using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Supervisors
{
    public class Supervisor : AuditableAggregateRoot<Guid>
    {
        private Supervisor() { }

        private Supervisor(string name) : base(Guid.NewGuid())
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BusinessRuleException("SUPERVISOR_NAME_REQUIRED", "El nombre del supervisor es requerido.");
            }

            Name = name;
            Active = true;
        }

        public static Supervisor Create(string name)
        {
            return new Supervisor(name);
        }

        internal void AssignGang(Gang gang)
        {
            if (!Active)
            {
                throw new BusinessRuleException("SUPERVISOR_INACTIVE", "No puede asignar una cuadrilla a un supervisor inactivo");
            }

            if (Gang is not null && Gang.Id != gang.Id)
            {
                throw new BusinessRuleException("SUPERVISOR_ALREADY_ASSIGNED", "El supervisor ya está asignado a otra cuadrilla");
            }

            Gang = gang;
        }

        public string Name { get; private set; } = string.Empty;
        public bool Active { get; private set; }
        public Gang? Gang { get; private set; }
    }
}
