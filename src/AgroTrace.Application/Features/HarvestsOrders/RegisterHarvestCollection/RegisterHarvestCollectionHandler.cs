using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection
{
    public sealed class RegisterHarvestCollectionHandler
        : IRequestHandler<RegisterHarvestCollectionCommand, RegisterHarvestCollectionResult>
    {
        private readonly IHarvestOrderRepository _harvestOrderRepository;
        private readonly IGangRepository _gangRepository;
        private readonly IClock _clock;
        private readonly IBusinessTimeZone _businessTimeZone;
        private readonly ICorrelationIdAccessor _correlationIdAccessor;

        public RegisterHarvestCollectionHandler(
            IHarvestOrderRepository harvestOrderRepository,
            IGangRepository gangRepository,
            IClock clock,
            IBusinessTimeZone businessTimeZone,
            ICorrelationIdAccessor correlationIdAccessor)
        {
            _harvestOrderRepository = harvestOrderRepository;
            _gangRepository = gangRepository;
            _clock = clock;
            _businessTimeZone = businessTimeZone;
            _correlationIdAccessor = correlationIdAccessor;
        }

        public async Task<RegisterHarvestCollectionResult> Handle(
            RegisterHarvestCollectionCommand request,
            CancellationToken cancellationToken)
        {
            var harvestOrder = await _harvestOrderRepository.GetByIdAsync(request.HarvestOrderId, cancellationToken);
            if (harvestOrder is null)
            {
                throw new NotFoundException(
                    "HARVEST_ORDER_NOT_FOUND",
                    "No se encontró la orden de cosecha especificada.");
            }

            var gang = await _gangRepository.GetByIdAsync(harvestOrder.GangId, cancellationToken);
            if (gang is null)
            {
                throw new NotFoundException(
                    "GANG_NOT_FOUND",
                    "No se encontró la cuadrilla asociada a la orden de cosecha.");
            }

            if (!gang.Active)
            {
                throw new InactiveRelatedEntityException(
                    "GANG_INACTIVE",
                    "No se puede registrar una cuadrilla que está inactiva");
            }

            var operatorExists = gang.Operators.Any(@operator => @operator.Id == request.OperatorId && @operator.Active);
            if (!operatorExists)
            {
                throw new NotFoundException(
                    "OPERATOR_NOT_FOUND_IN_GANG",
                    "No se encontró un operario activo con el identificador especificado en la cuadrilla de la orden de cosecha.");
            }

            harvestOrder.CreateCollection(
                _clock,
                request.OperatorId,
                request.QuantityCrates,
                request.WeightKilograms,
                _correlationIdAccessor.CorrelationId,
                request.DateCollection,
                request.TimeCollection,
                _businessTimeZone);

            var collection = harvestOrder.HarvestCollections.Last();
            decimal? remainingKilograms = harvestOrder.EstimatedGoalKilograms - harvestOrder.CumulativeKilograms;
            int acumulateCrates = harvestOrder.HarvestCollections.Sum(ho => ho.QuantityCrates);

            return new RegisterHarvestCollectionResult(
                collection.Id,
                harvestOrder.Id,
                collection.OperatorId,
                collection.DateTimeCollection,
                collection.QuantityCrates,
                collection.WeightKilograms,
                harvestOrder.CumulativeKilograms ?? 0m,
                acumulateCrates,
                remainingKilograms ?? 0m,
                harvestOrder.EstimatedGoalKilograms);
        }
    }
}
