using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Gangs.Entities;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class RegisterHarvestCollectionHandlerTests
{
    private static readonly Guid PlotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid GangId = Guid.Parse("7b1d2e34-9c8a-4f5b-8d6e-2a1b3c4d5e6f");

    private readonly IHarvestOrderRepository _harvestOrderRepository = Substitute.For<IHarvestOrderRepository>();
    private readonly IGangRepository _gangRepository = Substitute.For<IGangRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
    private readonly FixedBusinessTimeZone _businessTimeZone = new("America/Bogota");

    private RegisterHarvestCollectionHandler CreateHandler() =>
        new(_harvestOrderRepository, _gangRepository, _clock, _businessTimeZone, _correlation);

    [Fact]
    public async Task Handle_ValidCommand_AddsCollectionAndReturnsResult()
    {
        var harvestOrder = CreateHarvestOrder();
        var (gang, operatorId) = CreateGangWithOperator();
        _harvestOrderRepository.GetByIdAsync(harvestOrder.Id, Arg.Any<CancellationToken>()).Returns(harvestOrder);
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>()).Returns(gang);
        _correlation.CorrelationId.Returns("corr-1");

        var command = CreateCommand(harvestOrder.Id, operatorId);

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        result.HarvestOrderId.ShouldBe(harvestOrder.Id);
        result.OperatorId.ShouldBe(operatorId);
        result.DateTimeCollection.ShouldBe(_businessTimeZone.ToDateTimeOffset(command.DateCollection, command.TimeCollection));
        result.QuantityCrates.ShouldBe(12);
        result.WeightKilograms.ShouldBe(250.5m);
        result.CumulativeKilograms.ShouldBe(250.5m);
        result.AcumulateCrates.ShouldBe(12);
        result.RemainingKilograms.ShouldBe(1249.5m);
        result.EstimatedGoalKilograms.ShouldBe(1500m);

        harvestOrder.HarvestCollections.Count.ShouldBe(1);
        harvestOrder.CumulativeKilograms.ShouldBe(250.5m);
    }

    [Fact]
    public async Task Handle_UnknownHarvestOrder_ThrowsNotFound()
    {
        _harvestOrderRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((HarvestOrder?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(CreateCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));

        exception.Code.ShouldBe("HARVEST_ORDER_NOT_FOUND");
        await _gangRepository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
    }

    [Fact]
    public async Task Handle_UnknownGang_ThrowsNotFound()
    {
        var harvestOrder = CreateHarvestOrder();
        _harvestOrderRepository.GetByIdAsync(harvestOrder.Id, Arg.Any<CancellationToken>()).Returns(harvestOrder);
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>()).Returns((Gang?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(CreateCommand(harvestOrder.Id, Guid.NewGuid()), CancellationToken.None));

        exception.Code.ShouldBe("GANG_NOT_FOUND");
    }

    [Fact]
    public async Task Handle_InactiveGang_ThrowsInactiveRelatedEntityException()
    {
        var harvestOrder = CreateHarvestOrder();
        var gang = CreateInactiveGang();
        _harvestOrderRepository.GetByIdAsync(harvestOrder.Id, Arg.Any<CancellationToken>()).Returns(harvestOrder);
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>()).Returns(gang);

        var exception = await Should.ThrowAsync<InactiveRelatedEntityException>(() =>
            CreateHandler().Handle(CreateCommand(harvestOrder.Id, Guid.NewGuid()), CancellationToken.None));

        exception.Code.ShouldBe("GANG_INACTIVE");
        harvestOrder.HarvestCollections.ShouldBeEmpty();
    }

    [Fact]
    public async Task Handle_OperatorNotInGang_ThrowsNotFound()
    {
        var harvestOrder = CreateHarvestOrder();
        var (gang, _) = CreateGangWithOperator();
        _harvestOrderRepository.GetByIdAsync(harvestOrder.Id, Arg.Any<CancellationToken>()).Returns(harvestOrder);
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>()).Returns(gang);

        var command = CreateCommand(harvestOrder.Id, Guid.NewGuid());

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(command, CancellationToken.None));

        exception.Code.ShouldBe("OPERATOR_NOT_FOUND_IN_GANG");
        harvestOrder.HarvestCollections.ShouldBeEmpty();
    }

    private static RegisterHarvestCollectionCommand CreateCommand(Guid harvestOrderId, Guid operatorId) =>
        new()
        {
            HarvestOrderId = harvestOrderId,
            OperatorId = operatorId,
            QuantityCrates = 12,
            WeightKilograms = 250.5m,
            DateCollection = new DateOnly(2026, 12, 21),
            TimeCollection = new TimeOnly(9, 15, 0)
        };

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

    private (Gang Gang, Guid OperatorId) CreateGangWithOperator()
    {
        var gang = Gang.Create(
            "GANG-001",
            "Cuadrilla 1",
            Supervisor.Create("Supervisor 1"),
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            _clock,
            null);

        var @operator = Operator.Create("Operario 1");
        gang.AddOperator(@operator);
        return (gang, @operator.Id);
    }

    private Gang CreateInactiveGang()
    {
        var gang = Gang.Create(
            "GANG-001",
            "Cuadrilla 1",
            Supervisor.Create("Supervisor 1"),
            Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            _clock,
            null);
        gang.Deactivate();
        return gang;
    }
}
