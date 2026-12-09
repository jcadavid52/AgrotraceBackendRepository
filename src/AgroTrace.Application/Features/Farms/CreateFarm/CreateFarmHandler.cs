using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using MediatR;

namespace AgroTrace.Application.Features.Farms.CreateFarm;

public sealed class CreateFarmHandler : IRequestHandler<CreateFarmCommand, CreateFarmResult>
{
    private readonly IFarmRepository _repository;
    private readonly IClock _clock;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public CreateFarmHandler(
        IFarmRepository repository,
        IClock clock,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _repository = repository;
        _clock = clock;
        _correlationIdAccessor = correlationIdAccessor;
    }

    public async Task<CreateFarmResult> Handle(CreateFarmCommand request, CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var code = request.Code.Trim();
        var locationDto = request.Location;

        if (await _repository.ExistsWithNameAndCodeAsync(name, code, cancellationToken))
        {
            throw new ConflictException("FARM_NAME_CODE_DUPLICATED", "Ya existe una granja con ese nombre y código.");
        }

        var location = Location.Create(
            locationDto.Latitude,
            locationDto.Longitude,
            locationDto.Description.Trim(),
            locationDto.Altitude);

        var farm = Farm.Create(Guid.NewGuid(), name, location, code, _clock, _correlationIdAccessor.CorrelationId);

        await _repository.AddAsync(farm, cancellationToken);

        return new CreateFarmResult(
            farm.Id,
            farm.Name,
            farm.Code,
            new FarmLocationDto(
                farm.Location.Latitude,
                farm.Location.Longitude,
                farm.Location.Altitude,
                farm.Location.Description));
    }
}
