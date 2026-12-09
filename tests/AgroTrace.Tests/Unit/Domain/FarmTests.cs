using AgroTrace.Domain.Aggregates.Farms;
using AgroTrace.Domain.Aggregates.Farms.Events;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class FarmTests
{
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly Location _location = Location.Create(4.6, -74.1, "Vereda Chapinero", 2600);

    [Fact]
    public void Create_RaisesCreatedEventWithNameAndCode()
    {
        var farm = Farm.Create(Guid.NewGuid(), "Granja El Roble", _location, "GR-001", _clock, "corr-1");

        farm.DomainEvents.ShouldHaveSingleItem();

        var created = farm.DomainEvents.Single().ShouldBeOfType<FarmCreatedEvent>();
        created.AggregateId.ShouldBe(farm.Id);
        created.Name.ShouldBe("Granja El Roble");
        created.Code.ShouldBe("GR-001");
        created.CorrelationId.ShouldBe("corr-1");
    }

    [Fact]
    public void Create_UsesClockForEventTimestamp()
    {
        var farm = Farm.Create(Guid.NewGuid(), "Granja El Roble", _location, "GR-001", _clock, null);

        farm.DomainEvents.Single().OccurredAt.ShouldBe(_clock.UtcNow);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_ThrowsBusinessRuleException(string name)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Farm.Create(Guid.NewGuid(), name, _location, "GR-001", _clock, null));

        exception.Code.ShouldBe("NAME_FARM_REQUIRED");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankCode_ThrowsBusinessRuleException(string code)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Farm.Create(Guid.NewGuid(), "Granja El Roble", _location, code, _clock, null));

        exception.Code.ShouldBe("CODE_FARM_REQUIRED");
    }

    [Fact]
    public void Create_WithoutLocation_ThrowsBusinessRuleException()
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Farm.Create(Guid.NewGuid(), "Granja El Roble", null!, "GR-001", _clock, null));

        exception.Code.ShouldBe("LOCATION_FARM_REQUIRED");
    }
}
