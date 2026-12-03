using AgroTrace.Application.Ports.In;

namespace AgroTrace.Application.Features.Samples.GetSampleItem;

public sealed record GetSampleItemResult(Guid Id, string Name, DateTimeOffset CreatedAt);

public sealed class GetSampleItemQuery : IQuery<GetSampleItemResult?>
{
    public Guid Id { get; init; }
}
