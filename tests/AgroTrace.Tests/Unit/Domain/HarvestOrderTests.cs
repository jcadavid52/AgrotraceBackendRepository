using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Events;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class HarvestOrderTests
{
    private static readonly Guid PlotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid GangId = Guid.Parse("7b1d2e34-9c8a-4f5b-8d6e-2a1b3c4d5e6f");
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_RaisesCreatedEventWithHarvestOrderData()
    {
        var dateStart = new DateOnly(2026, 12, 20);
        var timeStart = new TimeOnly(8, 30, 0);

        var harvestOrder = HarvestOrder.Create(
            dateStart,
            timeStart,
            1500m,
            "Cosecha programada",
            PlotId,
            GangId,
            CutType.FIRST_EXPORT,
            _clock,
            "corr-1");

        harvestOrder.Id.ShouldNotBe(Guid.Empty);
        harvestOrder.DateTimeStart.ShouldBe(ToLocal(dateStart, timeStart));
        harvestOrder.EstimatedGoalKilograms.ShouldBe(1500m);
        harvestOrder.Observations.ShouldBe("Cosecha programada");
        harvestOrder.CutType.ShouldBe(CutType.FIRST_EXPORT);
        harvestOrder.PlotId.ShouldBe(PlotId);
        harvestOrder.GangId.ShouldBe(GangId);
        harvestOrder.CumulativeKilograms.ShouldBeNull();
        harvestOrder.DomainEvents.ShouldHaveSingleItem();

        var created = harvestOrder.DomainEvents.Single().ShouldBeOfType<CreatedHarvestOrderEvent>();
        created.AggregateId.ShouldBe(harvestOrder.Id);
        created.DateTimeStart.ShouldBe(harvestOrder.DateTimeStart);
        created.EstimatedGoalKilograms.ShouldBe(1500m);
        created.Observations.ShouldBe("Cosecha programada");
        created.CutType.ShouldBe(CutType.FIRST_EXPORT);
        created.PlotId.ShouldBe(PlotId);
        created.GangId.ShouldBe(GangId);
        created.CorrelationId.ShouldBe("corr-1");
    }

    [Fact]
    public void Create_UsesClockForEventTimestamp()
    {
        var harvestOrder = HarvestOrder.Create(
            new DateOnly(2026, 12, 20),
            new TimeOnly(8, 30, 0),
            1500m,
            null,
            PlotId,
            GangId,
            CutType.FIRST_EXPORT,
            _clock,
            null);

        harvestOrder.DomainEvents.Single().OccurredAt.ShouldBe(_clock.UtcNow);
    }

    [Fact]
    public void Create_WithoutCorrelationId_LeavesEventCorrelationNull()
    {
        var harvestOrder = HarvestOrder.Create(
            new DateOnly(2026, 12, 20),
            new TimeOnly(8, 30, 0),
            1500m,
            null,
            PlotId,
            GangId,
            CutType.NATIONAL,
            _clock,
            null);

        harvestOrder.DomainEvents.Single().CorrelationId.ShouldBeNull();
    }

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}
