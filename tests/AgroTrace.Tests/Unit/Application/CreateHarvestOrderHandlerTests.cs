using System.Reflection;
using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.Gangs.Entities;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Events;
using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateHarvestOrderHandlerTests
{
    private static readonly Guid PlotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid GangId = Guid.Parse("7b1d2e34-9c8a-4f5b-8d6e-2a1b3c4d5e6f");
    private static readonly Guid ProductId = Guid.Parse("4f8a2d10-1b3c-4d5e-9f60-1a2b3c4d5e6f");

    private readonly IHarvestOrderRepository _harvestOrderRepository = Substitute.For<IHarvestOrderRepository>();
    private readonly IPlotRepository _plotRepository = Substitute.For<IPlotRepository>();
    private readonly IGangRepository _gangRepository = Substitute.For<IGangRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    private CreateHarvestOrderHandler CreateHandler() =>
        new(_harvestOrderRepository, _plotRepository, _gangRepository, _clock, _correlation);

    private void SetupSuccessfulDependencies()
    {
        _correlation.CorrelationId.Returns("corr-1");
        _plotRepository.GetByIdWithApplicationFertilizersAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(Plot.Create(PlotId, 2.5m, "PARCELA-001", Guid.NewGuid(), Guid.NewGuid(), _clock, null));
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>())
            .Returns(CreateGang());
    }

    [Fact]
    public async Task Handle_ValidCommand_AddsHarvestOrderAndReturnsResult()
    {
        SetupSuccessfulDependencies();
        var command = new CreateHarvestOrderCommandBuilder()
            .WithPlotId(PlotId)
            .WithGangId(GangId)
            .Build();

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        result.DateTimeStart.ShouldBe(ToLocal(command.DateStart, command.TimeStart));
        result.EstimatedGoalKilograms.ShouldBe(command.EstimatedGoalKilograms);
        result.Observations.ShouldBe(command.Observations);
        result.CutType.ShouldBe(command.CutType);
        result.PlotId.ShouldBe(PlotId);
        result.GangId.ShouldBe(GangId);

        await _plotRepository.Received(1)
            .GetByIdWithApplicationFertilizersAsync(PlotId, Arg.Any<CancellationToken>());
        await _gangRepository.Received(1)
            .GetByIdAsync(GangId, Arg.Any<CancellationToken>());

        await _harvestOrderRepository.Received(1).AddAsync(
            Arg.Is<HarvestOrder>(order =>
                order.Id == result.Id
                && order.PlotId == PlotId
                && order.GangId == GangId
                && order.EstimatedGoalKilograms == command.EstimatedGoalKilograms
                && order.CutType == command.CutType
                && order.DomainEvents.Count == 1
                && ((CreatedHarvestOrderEvent)order.DomainEvents.Single()).CorrelationId == "corr-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownPlot_ThrowsNotFoundAndDoesNotQueryGangOrAdd()
    {
        _plotRepository.GetByIdWithApplicationFertilizersAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns((Plot?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(
                new CreateHarvestOrderCommandBuilder().WithPlotId(PlotId).WithGangId(GangId).Build(),
                CancellationToken.None));

        exception.Code.ShouldBe("PLOT_NOT_FOUND");
        await _gangRepository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_DateInsideGracePeriod_ThrowsRestrictiveInputAndDoesNotQueryGangOrAdd()
    {
        var plot = CreatePlotWithApplication(DateOnly.Parse("2026-12-10"));
        _plotRepository.GetByIdWithApplicationFertilizersAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(plot);

        var command = new CreateHarvestOrderCommandBuilder()
            .WithPlotId(PlotId)
            .WithGangId(GangId)
            .WithDateStart(new DateOnly(2026, 12, 12))
            .Build();

        var exception = await Should.ThrowAsync<RestrictiveInputFoundException>(() =>
            CreateHandler().Handle(command, CancellationToken.None));

        exception.Code.ShouldBe("RESTRICTIVE_INPUT_FOUND");
        exception.RestrictiveInputDetail.ApplicationFertilizerId.ShouldNotBe(Guid.Empty);
        exception.RestrictiveInputDetail.FertilizerProductName.ShouldBe("Fertilizante Foliar");
        exception.RestrictiveInputDetail.TypeFertilizer.ShouldBe(TypeFertilizer.Foliar);
        exception.RestrictiveInputDetail.DaysGracePeriod.ShouldBe(5);
        exception.RestrictiveInputDetail.DateTimeFinishGracePeriod
            .ShouldBe(ToLocal(DateOnly.Parse("2026-12-10"), new TimeOnly(10, 0, 0)).AddDays(5));
        exception.RestrictiveInputDetail.RemainingDays.ShouldBe(3);

        await _gangRepository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_DateAfterGracePeriod_AddsHarvestOrder()
    {
        var plot = CreatePlotWithApplication(DateOnly.Parse("2026-12-10"));
        _plotRepository.GetByIdWithApplicationFertilizersAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(plot);
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>())
            .Returns(CreateGang());

        var command = new CreateHarvestOrderCommandBuilder()
            .WithPlotId(PlotId)
            .WithGangId(GangId)
            .WithDateStart(new DateOnly(2026, 12, 20))
            .Build();

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        await _harvestOrderRepository.Received(1).AddAsync(
            Arg.Is<HarvestOrder>(order => order.PlotId == PlotId && order.GangId == GangId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownGang_ThrowsNotFoundAndDoesNotAdd()
    {
        SetupSuccessfulDependencies();
        _gangRepository.GetByIdAsync(GangId, Arg.Any<CancellationToken>())
            .Returns((Gang?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(
                new CreateHarvestOrderCommandBuilder().WithPlotId(PlotId).WithGangId(GangId).Build(),
                CancellationToken.None));

        exception.Code.ShouldBe("GANG_NOT_FOUND");
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    private Gang CreateGang() => Gang.Create(
        $"GANG-{Guid.NewGuid():N}",
        "Cuadrilla Norte",
        Supervisor.Create("Supervisor Norte"),
        Guid.NewGuid(),
        _clock,
        null);

    private Plot CreatePlotWithApplication(DateOnly dateApplyAt)
    {
        var plot = Plot.Create(PlotId, 2.5m, "PARCELA-001", Guid.NewGuid(), Guid.NewGuid(), _clock, null);
        var product = FertilizerProduct.Create(ProductId, "Fertilizante Foliar", TypeFertilizer.Foliar);
        var application = ApplicationFertilizer.Create(
            Guid.NewGuid(),
            3.5m,
            dateApplyAt,
            new TimeOnly(10, 0, 0),
            null,
            PlotId,
            product.Id,
            product.Type);

        SetPrivateProperty(application, nameof(ApplicationFertilizer.FertilizerProduct), product);
        SetPrivateProperty(application, nameof(ApplicationFertilizer.Plot), plot);

        var field = typeof(Plot).GetField("_applicationFertilizers", BindingFlags.Instance | BindingFlags.NonPublic);
        field.ShouldNotBeNull();
        ((List<ApplicationFertilizer>)field!.GetValue(plot)!).Add(application);

        return plot;
    }

    private static void SetPrivateProperty(object target, string propertyName, object value)
    {
        var property = target.GetType().GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        property.ShouldNotBeNull();
        property!.SetValue(target, value);
    }

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}
