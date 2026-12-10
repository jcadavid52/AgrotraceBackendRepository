using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Aggregates.Plots;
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
            Guid id,
            decimal dose,
            DateOnly dateStartApplyAt,
            TimeOnly timeStartApplyAt,
            string? observation,
            Guid plotId,
            Guid fertilizerProductId,
            TypeFertilizer typeFertilizer) : base(id)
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
            DateTimeStartApplyAt = ToLocalDateTimeOffset(dateStartApplyAt, timeStartApplyAt);
            DateTimeFinishGracePeriod = CalculateFinishDateGracePeriod(dateStartApplyAt, timeStartApplyAt, DaysGracePeriod);
        }

        public static ApplicationFertilizer Create(
            Guid id,
            decimal dose,
            DateOnly dateStartApplyAt,
            TimeOnly timeStartApplyAt,
            string? observation,
            Guid plotId,
            Guid fertilizerProductId,
            TypeFertilizer typeFertilizer)
        {
            return new ApplicationFertilizer(
                id,
                dose,
                dateStartApplyAt,
                timeStartApplyAt,
                observation,
                plotId,
                fertilizerProductId,
                typeFertilizer);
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

        private static DateTimeOffset ToLocalDateTimeOffset(DateOnly date, TimeOnly time)
        {
            var dateTime = date.ToDateTime(time);
            var offset = TimeZoneInfo.Local.GetUtcOffset(dateTime);
            return new DateTimeOffset(dateTime, offset);
        }

        private static DateTimeOffset CalculateFinishDateGracePeriod(
            DateOnly dateStartApplyAt,
            TimeOnly timeStartApplyAt,
            int daysGracePeriod)
        {
            var startDateTime = dateStartApplyAt.ToDateTime(timeStartApplyAt);
            var finishDateTime = startDateTime.AddDays(daysGracePeriod);
            var offset = TimeZoneInfo.Local.GetUtcOffset(finishDateTime);

            return new DateTimeOffset(finishDateTime, offset);
        }

        public decimal Dose { get; private set; }
        public DateTimeOffset DateTimeStartApplyAt { get; private set; }
        public DateTimeOffset DateTimeFinishGracePeriod { get; private set; }
        public int DaysGracePeriod { get; private set; }
        public string? Observation { get; private set; }
        public Guid PlotId { get; private set; }
        public Guid FertilizerProductId { get; private set; }
        public Plot Plot { get; private set; } = default!;
        public FertilizerProduct FertilizerProduct { get; private set; } = default!;
    }
}
