using AgroTrace.Application.Ports.In;
namespace AgroTrace.Application.Features.Samples.CreateSampleItem;

public sealed record CreateSampleItemResult(Guid Id, string Name);

public sealed class CreateSampleItemCommand : ICommand<CreateSampleItemResult>
{
    public string Name { get; init; } = string.Empty;
}
