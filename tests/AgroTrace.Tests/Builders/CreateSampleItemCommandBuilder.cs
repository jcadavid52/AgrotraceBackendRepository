using AgroTrace.Application.Features.Samples.CreateSampleItem;

namespace AgroTrace.Tests.Builders;

public sealed class CreateSampleItemCommandBuilder
{
    private string _name = "Elemento de prueba";

    public CreateSampleItemCommandBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public CreateSampleItemCommand Build() => new() { Name = _name };
}
