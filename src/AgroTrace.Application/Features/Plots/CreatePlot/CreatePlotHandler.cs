using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.Plots.CreatePlot
{
    public sealed class CreatePlotHandler : IRequestHandler<CreatePlotCommand, CreatePlotResult>
    {
        private readonly IPlotRepository _plotRepository;
        private readonly IFarmRepository _farmRepository;
        private readonly ICropVarietyRepository _cropVarietyRepository;
        private readonly IClock _clock;
        private readonly ICorrelationIdAccessor _correlationIdAccessor;

        public CreatePlotHandler(
            IPlotRepository plotRepository,
            IFarmRepository farmRepository,
            ICropVarietyRepository cropVarietyRepository,
            IClock clock,
            ICorrelationIdAccessor correlationIdAccessor)
        {
            _plotRepository = plotRepository;
            _farmRepository = farmRepository;
            _cropVarietyRepository = cropVarietyRepository;
            _correlationIdAccessor = correlationIdAccessor;
            _clock = clock;
        }

        public async Task<CreatePlotResult> Handle(CreatePlotCommand request, CancellationToken cancellationToken)
        {
            string code = request.Code.Trim();
            bool existingPlot = await _plotRepository.ExistsWithCodeAsync(code, cancellationToken);
            bool existingFarm = await _farmRepository.ExistsByIdAsync(request.FarmId, cancellationToken);
            bool existingCropVariety = await _cropVarietyRepository.ExistsByIdAsync(request.CropVarietyId, cancellationToken);

            if (existingPlot)
            {
                throw new ConflictException("PLOT_CODE_DUPLICATED", "Ya existe una parcela con ese código.");
            }

            if (!existingFarm)
            {
                throw new NotFoundException("FARM_NOT_FOUND", "No se encontró la finca especificada.");
            }

            if (!existingCropVariety)
            {
                throw new NotFoundException("CROP_VARIETY_NOT_FOUND", "No se encontró la variedad de cultivo especificada.");
            }

            var plot = Plot.Create(
                Guid.NewGuid(),
                request.Hectares,
                code,
                request.FarmId,
                request.CropVarietyId,
                _clock,
                _correlationIdAccessor.CorrelationId);

            await _plotRepository.AddAsync(plot, cancellationToken);

            return new CreatePlotResult(
                plot.Id,
                plot.OperativeStatus,
                plot.Code,
                plot.CropVarietyId,
                plot.Hectares,
                plot.FarmId);
        }
    }
}
