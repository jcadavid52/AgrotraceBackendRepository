using AgroTrace.Application.Exceptions;
using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer
{
    public sealed class CreateApplicationFertilizerHandler
        : IRequestHandler<CreateApplicationFertilizerCommand, CreateApplicationFertilizerResult>
    {
        private readonly IApplicationFertilizerRepository _applicationFertilizerRepository;
        private readonly IFertilizerProductRepository _fertilizerProductRepository;
        private readonly IPlotRepository _plotRepository;
        private readonly IBusinessTimeZone _businessTimeZone;

        public CreateApplicationFertilizerHandler(
            IApplicationFertilizerRepository applicationFertilizerRepository,
            IFertilizerProductRepository fertilizerProductRepository,
            IPlotRepository plotRepository,
            IBusinessTimeZone businessTimeZone)
        {
            _applicationFertilizerRepository = applicationFertilizerRepository;
            _fertilizerProductRepository = fertilizerProductRepository;
            _plotRepository = plotRepository;
            _businessTimeZone = businessTimeZone;
        }

        public async Task<CreateApplicationFertilizerResult> Handle(
            CreateApplicationFertilizerCommand request,
            CancellationToken cancellationToken)
        {
            var fertilizerProduct = await _fertilizerProductRepository.GetByIdAsync(request.FertilizerProductId, cancellationToken);
            if (fertilizerProduct is null)
            {
                throw new NotFoundException(
                    "FERTILIZER_PRODUCT_NOT_FOUND",
                    "No se encontró el producto fertilizante especificado.");
            }

            var plotExists = await _plotRepository.ExistsByIdAsync(request.PlotId, cancellationToken);
            if (!plotExists)
            {
                throw new NotFoundException(
                    "PLOT_NOT_FOUND",
                    "No se encontró el lote especificado.");
            }

            var applicationFertilizer = ApplicationFertilizer.Create(
                request.Dose,
                request.DateApplyAt,
                request.TimeApplyAt,
                request.Observation,
                request.PlotId,
                request.FertilizerProductId,
                fertilizerProduct.Type,
                _businessTimeZone);

            await _applicationFertilizerRepository.AddAsync(applicationFertilizer, cancellationToken);

            return new CreateApplicationFertilizerResult(
                applicationFertilizer.Id,
                applicationFertilizer.DateTimeStartApplyAt,
                applicationFertilizer.DateTimeFinishGracePeriod,
                applicationFertilizer.DaysGracePeriod,
                applicationFertilizer.Dose);
        }
    }
}
