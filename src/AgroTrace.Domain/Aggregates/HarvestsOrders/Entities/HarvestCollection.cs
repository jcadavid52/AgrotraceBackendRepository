using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.HarvestsOrders.Entities
{
    public sealed class HarvestCollection : AuditableEntity<Guid>
    {
        private HarvestCollection() { }
        private HarvestCollection(
            Guid operatorId,
            int quantityCrates,
            decimal weightKilograms,
            DateTimeOffset dateTimeCollection) : base(Guid.NewGuid())
        {
            if (operatorId == Guid.Empty)
                throw new BusinessRuleException("HARVEST_COLLECTION_OPERATOR_REQUIRED", "El identificador del operario es obligatorio.");

            if (dateTimeCollection == default)
                throw new BusinessRuleException("HARVEST_COLLECTION_DATETIME_REQUIRED", "La fecha y hora de recolección de cosecha es obligatoria");

            if (quantityCrates <= 0)
                throw new BusinessRuleException("HARVEST_COLLECTION_QUANTITY_CRATES_INVALID", "La cantidad de canastas debe ser mayor a cero.");

            if (weightKilograms <= 0)
                throw new BusinessRuleException("HARVEST_COLLECTION_WEIGHT_INVALID", "El peso en kilogramos debe ser mayor a cero.");

            OperatorId = operatorId;
            QuantityCrates = quantityCrates;
            WeightKilograms = weightKilograms;
            DateTimeCollection = dateTimeCollection;
        }

        internal static HarvestCollection Create(
            Guid operatorId,
            int quantityCrates,
            decimal weightKilograms,
            DateOnly dateCollection,
            TimeOnly timeCollection,
            IBusinessTimeZone businessTimeZone)
        {
            var dateTimeCollection = businessTimeZone.ToDateTimeOffset(dateCollection, timeCollection);
            return new HarvestCollection(operatorId, quantityCrates, weightKilograms, dateTimeCollection);
        }

        public decimal WeightKilograms { get; private set; }
        public int QuantityCrates { get; private set; }
        public Guid OperatorId { get; private set; }
        public DateTimeOffset DateTimeCollection { get; private set; }
    }
}
