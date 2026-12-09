using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Aggregates.Plots.Events;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class PlotTests
{
    private static readonly Guid FarmId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid CropVarietyId = Guid.Parse("8f6f9c1e-6f4a-4f5a-9b3e-2a1d0c9b8a71");
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_RaisesCreatedEventWithPlotData()
    {
        var id = Guid.NewGuid();

        var plot = Plot.Create(id, 2.5m, "PARCELA-001", FarmId, CropVarietyId, _clock, "corr-1");

        plot.Id.ShouldBe(id);
        plot.Hectares.ShouldBe(2.5m);
        plot.Code.ShouldBe("PARCELA-001");
        plot.OperativeStatus.ShouldBe(OperativeStatus.Active);
        plot.FarmId.ShouldBe(FarmId);
        plot.CropVarietyId.ShouldBe(CropVarietyId);
        plot.DomainEvents.ShouldHaveSingleItem();

        var created = plot.DomainEvents.Single().ShouldBeOfType<PlotCreatedEvent>();
        created.AggregateId.ShouldBe(id);
        created.Code.ShouldBe("PARCELA-001");
        created.OperativeStatus.ShouldBe(OperativeStatus.Active);
        created.Hectares.ShouldBe(2.5m);
        created.FarmId.ShouldBe(FarmId);
        created.CropVarietyId.ShouldBe(CropVarietyId);
        created.CorrelationId.ShouldBe("corr-1");
    }

    [Fact]
    public void Create_UsesClockForEventTimestamp()
    {
        var plot = Plot.Create(Guid.NewGuid(), 2.5m, "PARCELA-001", FarmId, CropVarietyId, _clock, null);

        plot.DomainEvents.Single().OccurredAt.ShouldBe(_clock.UtcNow);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.5)]
    public void Create_WithNonPositiveHectares_ThrowsBusinessRuleException(decimal hectares)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Plot.Create(Guid.NewGuid(), hectares, "PARCELA-001", FarmId, CropVarietyId, _clock, null));

        exception.Code.ShouldBe("HECTARES_PLOT_REQUIRED");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankCode_ThrowsBusinessRuleException(string code)
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Plot.Create(Guid.NewGuid(), 2.5m, code, FarmId, CropVarietyId, _clock, null));

        exception.Code.ShouldBe("CODE_PLOT_REQUIRED");
    }

    [Fact]
    public void Create_WithEmptyFarmId_ThrowsBusinessRuleException()
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Plot.Create(Guid.NewGuid(), 2.5m, "PARCELA-001", Guid.Empty, CropVarietyId, _clock, null));

        exception.Code.ShouldBe("FARM_ID_PLOT_REQUIRED");
    }

    [Fact]
    public void Create_WithEmptyCropVarietyId_ThrowsBusinessRuleException()
    {
        var exception = Should.Throw<BusinessRuleException>(() =>
            Plot.Create(Guid.NewGuid(), 2.5m, "PARCELA-001", FarmId, Guid.Empty, _clock, null));

        exception.Code.ShouldBe("CROP_VARIETY_ID_PLOT_REQUIRED");
    }
}
