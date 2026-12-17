using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;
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
        private readonly IApplicationFertilizerRepository _applicationFertilizerRepository;
        private readonly IClock _clock;
        private readonly IBusinessTimeZone _businessTimeZone;
        private readonly ICorrelationIdAccessor _correlationIdAccessor;

        public CreateHarvestOrderHandler(
            IHarvestOrderRepository harvestOrderRepository,
            IPlotRepository plotRepository,
            IGangRepository gangRepository,
            IApplicationFertilizerRepository applicationFertilizerRepository,
            IClock clock,
            IBusinessTimeZone businessTimeZone,
            ICorrelationIdAccessor correlationIdAccessor)
        {
            _harvestOrderRepository = harvestOrderRepository;
            _plotRepository = plotRepository;
            _gangRepository = gangRepository;
            _applicationFertilizerRepository = applicationFertilizerRepository;
            _clock = clock;
            _businessTimeZone = businessTimeZone;
            _correlationIdAccessor = correlationIdAccessor;
        }

        public async Task<CreateHarvestOrderResult> Handle(
            CreateHarvestOrderCommand request,
            CancellationToken cancellationToken)
        {
            var plotExists = await _plotRepository.ExistsByIdAsync(request.PlotId, cancellationToken);
            if (!plotExists)
            {
                throw new NotFoundException(
                    "PLOT_NOT_FOUND",
                    "No se encontró el lote especificado.");
            }

            var restrictiveInput = await _applicationFertilizerRepository.GetRestrictiveByPlotAsync(request.PlotId, request.DateStart, cancellationToken);

            if (restrictiveInput != null)
            {
                var finishDate = DateOnly.FromDateTime(restrictiveInput.DateTimeFinishGracePeriod.DateTime);
                var remainingDays = finishDate.DayNumber - request.DateStart.DayNumber;

                var restrictiveInputDetailDto = new RestrictiveInputDetailDto(
                        restrictiveInput.ApplicationFertilizerId,
                        restrictiveInput.FertilizerProductName,
                        restrictiveInput.TypeFertilizer,
                        restrictiveInput.DateStartApplyAt,
                        restrictiveInput.DaysGracePeriod,
                        restrictiveInput.DateTimeFinishGracePeriod,
                        remainingDays);

                throw new RestrictiveInputFoundException(
                    "RESTRICTIVE_INPUT_FOUND",
                    "Se encontró un producto restringido para la fecha de inicio de la cosecha.",
                    restrictiveInputDetailDto);
            }

            var gangExists = await _gangRepository.ExistsByIdAsync(request.GangId, cancellationToken);
            if (!gangExists)
            {
                throw new NotFoundException(
                    "GANG_NOT_FOUND",
                    "No se encontró la cuadrilla especificada.");
            }

            var harvestOrder = HarvestOrder.Create(
                request.DateStart,
                request.TimeStart,
                request.EstimatedGoalKilograms,
                request.Observations?.Trim(),
                request.PlotId,
                request.GangId,
                request.CutType,
                _clock,
                _businessTimeZone,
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
