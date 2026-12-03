using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Common;
using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Samples;
using MediatR;

namespace AgroTrace.Application.Features.Samples.CreateSampleItem;

public sealed class CreateSampleItemHandler : IRequestHandler<CreateSampleItemCommand, CreateSampleItemResult>
{
    private readonly ISampleRepository _repository;
    private readonly IClock _clock;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public CreateSampleItemHandler(
        ISampleRepository repository,
        IClock clock,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _repository = repository;
        _clock = clock;
        _correlationIdAccessor = correlationIdAccessor;
    }

    public async Task<CreateSampleItemResult> Handle(
        CreateSampleItemCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();

        // SAMPLE: consulta específica del repositorio, no disponible en el genérico.
        if (await _repository.ExistsWithNameAsync(name, cancellationToken))
        {
            throw new ConflictException("SAMPLE_NAME_DUPLICATED", "Ya existe un elemento con ese nombre.");
        }

        var item = SampleItem.Create(name, _clock, _correlationIdAccessor.CorrelationId);

        await _repository.AddAsync(item, cancellationToken);

        return new CreateSampleItemResult(item.Id, item.Name);
    }
}
