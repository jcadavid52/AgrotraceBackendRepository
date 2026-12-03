using AgroTrace.Domain.Common;
using AgroTrace.Domain.Samples;
using AgroTrace.Tests.Support;

namespace AgroTrace.Tests.Builders;

public sealed class SampleItemBuilder
{
    private string _name = "Elemento de prueba";
    private string? _correlationId;
    private IClock _clock = new FixedClock(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    public SampleItemBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public SampleItemBuilder WithCorrelationId(string? correlationId)
    {
        _correlationId = correlationId;
        return this;
    }

    public SampleItemBuilder WithClock(IClock clock)
    {
        _clock = clock;
        return this;
    }

    public SampleItem Build() => SampleItem.Create(_name, _clock, _correlationId);
}
