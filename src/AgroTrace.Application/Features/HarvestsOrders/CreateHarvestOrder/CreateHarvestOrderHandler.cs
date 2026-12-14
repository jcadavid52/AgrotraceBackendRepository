using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder
{
    public sealed class CreateHarvestOrderHandler : IRequestHandler<CreateHarvestOrderCommand, CreateHarvestOrderResult>
    {
        private readonly IHarvestOrderRepository _harvestOrderRepository;
        private readonly IPlotRepository _plotRepository;
        private readonly IGangRepository _gangRepository;
        private readonly IClock _clock;
        private readonly ICorrelationIdAccessor _correlationIdAccessor;

        public CreateHarvestOrderHandler(
            IHarvestOrderRepository harvestOrderRepository,
            IPlotRepository plotRepository,
            IGangRepository gangRepository,
            IClock clock,
            ICorrelationIdAccessor correlationIdAccessor)
        {
            _harvestOrderRepository = harvestOrderRepository;
            _plotRepository = plotRepository;
            _gangRepository = gangRepository;
            _clock = clock;
            _correlationIdAccessor = correlationIdAccessor;
        }

        public async Task<CreateHarvestOrderResult> Handle(
            CreateHarvestOrderCommand request,
            CancellationToken cancellationToken)
        {
            var plot = await _plotRepository.GetByIdWithApplicationFertilizersAsync(request.PlotId, cancellationToken);
            if (plot is null)
            {
                throw new NotFoundException(
                    "PLOT_NOT_FOUND",
                    "No se encontró el lote especificado.");
            }

            var restrictiveInput = plot.GetRestrictiveInput(request.DateStart);

            if (restrictiveInput != null)
            {
                throw new RestrictiveInputFoundException(
                    "RESTRICTIVE_INPUT_FOUND",
                    "Se encontró un producto restringido para la fecha de inicio de la cosecha.",
                    restrictiveInput);
            }

            var gang = await _gangRepository.GetByIdAsync(request.GangId, cancellationToken);
            if (gang is null)
            {
                throw new NotFoundException(
                    "GANG_NOT_FOUND",
                    "No se encontró la cuadrilla especificada.");
            }

            var harvestOrder = HarvestOrder.Create(
                request.DateStart,
                request.TimeStart,
                request.EstimatedGoalKilograms,
                request.Observations,
                request.PlotId,
                request.GangId,
                request.CutType,
                _clock,
                _correlationIdAccessor.CorrelationId);

            await _harvestOrderRepository.AddAsync(harvestOrder, cancellationToken);

            return new CreateHarvestOrderResult(
                harvestOrder.Id,
                harvestOrder.DateTimeStart,
                harvestOrder.EstimatedGoalKilograms,
                harvestOrder.Observations,
                harvestOrder.CutType,
                harvestOrder.PlotId,
                harvestOrder.GangId);
        }
    }
}
