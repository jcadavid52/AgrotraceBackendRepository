using AgroTrace.Api.Contracts.Samples;

namespace AgroTrace.Tests.Builders;

public sealed class CreateSampleItemRequestBuilder
{
    private string _name = "Elemento de prueba";

    public CreateSampleItemRequestBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public CreateSampleItemRequest Build() => new(_name);
}
