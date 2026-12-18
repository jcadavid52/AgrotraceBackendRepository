using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Events;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Tests.Support;
using Shouldly;

namespace AgroTrace.Tests.Unit.Domain;

public sealed class HarvestOrderTests
{
    private static readonly Guid PlotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid GangId = Guid.Parse("7b1d2e34-9c8a-4f5b-8d6e-2a1b3c4d5e6f");
    private static readonly Guid OperatorId = Guid.Parse("9f4a1c2d-3b6e-4a8f-9d2c-1b3a5c7d9e0f");
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly FixedBusinessTimeZone _businessTimeZone = new("America/Bogota");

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
            _businessTimeZone,
            "corr-1");

        harvestOrder.Id.ShouldNotBe(Guid.Empty);
        harvestOrder.DateTimeStart.ShouldBe(_businessTimeZone.ToDateTimeOffset(dateStart, timeStart));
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
            _businessTimeZone,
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
            _businessTimeZone,
            null);

        harvestOrder.DomainEvents.Single().CorrelationId.ShouldBeNull();
    }

    [Fact]
    public void CreateCollection_AddsCollectionUpdatesCumulativeAndRaisesEvent()
    {
        var harvestOrder = CreateHarvestOrder();
        harvestOrder.ClearDomainEvents();

        var dateCollection = new DateOnly(2026, 12, 21);
        var timeCollection = new TimeOnly(9, 15, 0);

        harvestOrder.CreateCollection(
            _clock,
            OperatorId,
            12,
            250.5m,
            "corr-collection-1",
            dateCollection,
            timeCollection,
            _businessTimeZone);

        harvestOrder.CumulativeKilograms.ShouldBe(250.5m);
        harvestOrder.HarvestCollections.Count.ShouldBe(1);

        var collection = harvestOrder.HarvestCollections.Single();
        collection.Id.ShouldNotBe(Guid.Empty);
        collection.OperatorId.ShouldBe(OperatorId);
        collection.QuantityCrates.ShouldBe(12);
        collection.WeightKilograms.ShouldBe(250.5m);
        collection.DateTimeCollection.ShouldBe(_businessTimeZone.ToDateTimeOffset(dateCollection, timeCollection));

        var createdEvent = harvestOrder.DomainEvents.Single().ShouldBeOfType<CreatedRecollectionEvent>();
        createdEvent.AggregateId.ShouldBe(collection.Id);
        createdEvent.CorrelationId.ShouldBe("corr-collection-1");
        createdEvent.OccurredAt.ShouldBe(_clock.UtcNow);
    }

    [Fact]
    public void CreateCollection_MultipleCollections_AccumulatesKilogramsAndCrates()
    {
        var harvestOrder = CreateHarvestOrder();

        harvestOrder.CreateCollection(_clock, OperatorId, 10, 100m, null, new DateOnly(2026, 12, 21), new TimeOnly(8, 0, 0), _businessTimeZone);
        harvestOrder.CreateCollection(_clock, OperatorId, 5, 40.25m, null, new DateOnly(2026, 12, 21), new TimeOnly(10, 0, 0), _businessTimeZone);

        harvestOrder.CumulativeKilograms.ShouldBe(140.25m);
        harvestOrder.HarvestCollections.Count.ShouldBe(2);
        harvestOrder.HarvestCollections.Sum(c => c.QuantityCrates).ShouldBe(15);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateCollection_NonPositiveWeight_ThrowsBusinessRuleException(decimal weightKilograms)
    {
        var harvestOrder = CreateHarvestOrder();

        var exception = Should.Throw<BusinessRuleException>(() =>
            harvestOrder.CreateCollection(
                _clock,
                OperatorId,
                10,
                weightKilograms,
                null,
                new DateOnly(2026, 12, 21),
                new TimeOnly(8, 0, 0),
                _businessTimeZone));

        exception.Code.ShouldBe("HARVEST_COLLECTION_WEIGHT_INVALID");
        harvestOrder.HarvestCollections.ShouldBeEmpty();
        harvestOrder.CumulativeKilograms.ShouldBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void CreateCollection_NonPositiveQuantityCrates_ThrowsBusinessRuleException(int quantityCrates)
    {
        var harvestOrder = CreateHarvestOrder();

        var exception = Should.Throw<BusinessRuleException>(() =>
            harvestOrder.CreateCollection(
                _clock,
                OperatorId,
                quantityCrates,
                100m,
                null,
                new DateOnly(2026, 12, 21),
                new TimeOnly(8, 0, 0),
                _businessTimeZone));

        exception.Code.ShouldBe("HARVEST_COLLECTION_QUANTITY_CRATES_INVALID");
    }

    [Fact]
    public void CreateCollection_EmptyOperator_ThrowsBusinessRuleException()
    {
        var harvestOrder = CreateHarvestOrder();

        var exception = Should.Throw<BusinessRuleException>(() =>
            harvestOrder.CreateCollection(
                _clock,
                Guid.Empty,
                10,
                100m,
                null,
                new DateOnly(2026, 12, 21),
                new TimeOnly(8, 0, 0),
                _businessTimeZone));

        exception.Code.ShouldBe("HARVEST_COLLECTION_OPERATOR_REQUIRED");
    }

    private HarvestOrder CreateHarvestOrder() =>
        HarvestOrder.Create(
            new DateOnly(2026, 12, 20),
            new TimeOnly(8, 30, 0),
            1500m,
            "Cosecha programada",
            PlotId,
            GangId,
            CutType.FIRST_EXPORT,
            _clock,
            _businessTimeZone,
            "corr-1");
}
