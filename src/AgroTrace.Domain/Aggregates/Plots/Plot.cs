using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.CropsVarieties;
using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;
using AgroTrace.Domain.Aggregates.Plots.Events;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;

namespace AgroTrace.Domain.Aggregates.Plots
{
    public class Plot : AuditableAggregateRoot<Guid>
    {
        private Plot()
        {
        }

        private Plot(
            Guid Id,
            decimal hectares,
            string code,
            OperativeStatus operativeStatus,
            Guid farmId,
            Guid cropVarietyId)
            : base(Id)
        {

            if (hectares <= 0)
                throw new BusinessRuleException("HECTARES_PLOT_REQUIRED", "Los hectáreos de la parcela son obligatorios.");

            if (string.IsNullOrWhiteSpace(code))
                throw new BusinessRuleException("CODE_PLOT_REQUIRED", "El código de la parcela es obligatorio.");

            if (farmId == Guid.Empty)
                throw new BusinessRuleException("FARM_ID_PLOT_REQUIRED", "El ID de la finca es obligatorio.");

            if (cropVarietyId == Guid.Empty)
                throw new BusinessRuleException("CROP_VARIETY_ID_PLOT_REQUIRED", "El ID de la variedad de cultivo es obligatorio.");

            Hectares = hectares;
            Code = code;
            OperativeStatus = operativeStatus;
            FarmId = farmId;
            CropVarietyId = cropVarietyId;
        }

        public static Plot Create(
            Guid Id,
            decimal hectares,
            string code,
            Guid farmId,
            Guid cropVarietyId,
            IClock clock,
            string? CorrelationId)
        {
            var plot = new Plot(Id, hectares, code, OperativeStatus.Active, farmId, cropVarietyId);

            plot.Raise(new PlotCreatedEvent(
                plot.Id,
                clock,
                CorrelationId,
                plot.Code,
                plot.OperativeStatus,
                plot.Hectares,
                plot.FarmId,
                plot.CropVarietyId
            ));

            return plot;
        }

        public decimal Hectares { get; private set; }
        public string Code { get; private set; } = string.Empty;
        public OperativeStatus OperativeStatus { get; private set; }
        public Guid FarmId { get; private set; }
        public Guid CropVarietyId { get; private set; }
    }
}
