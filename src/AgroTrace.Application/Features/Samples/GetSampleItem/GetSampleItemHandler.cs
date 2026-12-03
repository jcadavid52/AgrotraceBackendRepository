using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Repositories;
using AgroTrace.Domain.Samples;
using MediatR;

namespace AgroTrace.Application.Features.Samples.GetSampleItem;

// SAMPLE: ejemplo de cache-aside. Eliminar junto con el feature de ejemplo.
public sealed class GetSampleItemHandler : IRequestHandler<GetSampleItemQuery, GetSampleItemResult?>
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    private readonly IReadRepository<SampleItem, Guid> _repository;
    private readonly ICacheService _cache;

    public GetSampleItemHandler(
        IReadRepository<SampleItem, Guid> repository,
        ICacheService cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<GetSampleItemResult?> Handle(
        GetSampleItemQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"sample:{request.Id}";

        var cached = await _cache.GetAsync<GetSampleItemResult>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item is null)
        {
            return null;
        }

        var result = new GetSampleItemResult(item.Id, item.Name, item.CreatedAt);

        await _cache.SetAsync(cacheKey, result, CacheTtl, cancellationToken);

        return result;
    }
}
