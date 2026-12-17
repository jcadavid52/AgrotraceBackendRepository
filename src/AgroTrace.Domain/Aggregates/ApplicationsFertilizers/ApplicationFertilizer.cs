using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.ApplicationsFertilizers
{
    public class ApplicationFertilizer : AuditableAggregateRoot<Guid>
    {
        private ApplicationFertilizer()
        {
        }

        private ApplicationFertilizer(
            decimal dose,
            DateOnly dateStartApplyAt,
            TimeOnly timeStartApplyAt,
            string? observation,
            Guid plotId,
            Guid fertilizerProductId,
            TypeFertilizer typeFertilizer,
            IBusinessTimeZone businessTimeZone) : base(Guid.NewGuid())
        {
            if (dose <= 0)
                throw new BusinessRuleException("APPLICATION_FERTILIZER_DOSE_INVALID", "La dosis debe ser mayor a cero.");

            if (dateStartApplyAt == default)
                throw new BusinessRuleException("APPLICATION_FERTILIZER_DATE_REQUIRED", "La fecha de aplicación es obligatoria.");

            if (observation is not null && string.IsNullOrWhiteSpace(observation))
                throw new BusinessRuleException("APPLICATION_FERTILIZER_OBSERVATION_INVALID", "La observación no puede estar vacía o contener solo espacios en blanco.");

            if (plotId == Guid.Empty)
                throw new BusinessRuleException("APPLICATION_FERTILIZER_PLOT_ID_REQUIRED", "El identificador del lote es obligatorio.");

            if (fertilizerProductId == Guid.Empty)
                throw new BusinessRuleException("APPLICATION_FERTILIZER_FERTILIZER_PRODUCT_ID_REQUIRED", "El identificador del producto fertilizante es obligatorio.");

            Dose = dose;
            Observation = observation?.Trim();
            PlotId = plotId;
            FertilizerProductId = fertilizerProductId;
            DaysGracePeriod = CalculateDaysGracePeriod(typeFertilizer);
            DateTimeStartApplyAt = businessTimeZone.ToDateTimeOffset(dateStartApplyAt, timeStartApplyAt);

            var finishLocal = dateStartApplyAt.ToDateTime(timeStartApplyAt).AddDays(DaysGracePeriod);
            DateTimeFinishGracePeriod = businessTimeZone.ToDateTimeOffset(
                DateOnly.FromDateTime(finishLocal),
                TimeOnly.FromDateTime(finishLocal));
        }

        public static ApplicationFertilizer Create(
            decimal dose,
            DateOnly dateStartApplyAt,
            TimeOnly timeStartApplyAt,
            string? observation,
            Guid plotId,
            Guid fertilizerProductId,
            TypeFertilizer typeFertilizer,
            IBusinessTimeZone businessTimeZone)
        {
            return new ApplicationFertilizer(
                dose,
                dateStartApplyAt,
                timeStartApplyAt,
                observation,
                plotId,
                fertilizerProductId,
                typeFertilizer,
                businessTimeZone);
        }

        private static int CalculateDaysGracePeriod(TypeFertilizer typeFertilizer)
        {
            return typeFertilizer switch
            {
                TypeFertilizer.Foliar => 5,
                TypeFertilizer.Edaphic => 10,
                TypeFertilizer.Organic => 20,
                TypeFertilizer.Biological => 4,
                TypeFertilizer.Fertigation => 7,
                _ => throw new BusinessRuleException("APPLICATION_FERTILIZER_TYPE_INVALID", "El tipo de fertilizante no es válido."),
            };
        }

        public decimal Dose { get; private set; }
        public DateTimeOffset DateTimeStartApplyAt { get; private set; }
        public DateTimeOffset DateTimeFinishGracePeriod { get; private set; }
        public int DaysGracePeriod { get; private set; }
        public string? Observation { get; private set; }
        public Guid PlotId { get; private set; }
        public Guid FertilizerProductId { get; private set; }
    }
}
