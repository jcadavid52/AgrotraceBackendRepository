using System.Reflection;
using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Aggregates.Gangs;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Dtos;
using AgroTrace.Domain.Aggregates.HarvestsOrders.Events;
using AgroTrace.Domain.Aggregates.Supervisors;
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
    private readonly IApplicationFertilizerRepository _applicationFertilizerRepository = Substitute.For<IApplicationFertilizerRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    private CreateHarvestOrderHandler CreateHandler() =>
        new(_harvestOrderRepository, _plotRepository, _gangRepository, _applicationFertilizerRepository, _clock, _correlation);

    private void SetupSuccessfulDependencies()
    {
        _correlation.CorrelationId.Returns("corr-1");
        _plotRepository.ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(true);
        _applicationFertilizerRepository.GetRestrictiveByPlotAsync(PlotId, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns((RestrictiveInputDetailDto?)null);
        _gangRepository.ExistsByIdAsync(GangId, Arg.Any<CancellationToken>())
            .Returns(true);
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
            .ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>());
        await _applicationFertilizerRepository.Received(1)
            .GetRestrictiveByPlotAsync(PlotId, command.DateStart, Arg.Any<CancellationToken>());
        await _gangRepository.Received(1)
            .ExistsByIdAsync(GangId, Arg.Any<CancellationToken>());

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
    public async Task Handle_UnknownPlot_ThrowsNotFoundAndDoesNotQueryDependenciesOrAdd()
    {
        _plotRepository.ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(false);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(
                new CreateHarvestOrderCommandBuilder().WithPlotId(PlotId).WithGangId(GangId).Build(),
                CancellationToken.None));

        exception.Code.ShouldBe("PLOT_NOT_FOUND");
        await _applicationFertilizerRepository.DidNotReceiveWithAnyArgs()
            .GetRestrictiveByPlotAsync(default, default, default);
        await _gangRepository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_RestrictiveInputFound_ThrowsRestrictiveInputAndDoesNotQueryGangOrAdd()
    {
        var restrictiveInput = CreateRestrictiveInputDto(DateOnly.Parse("2026-12-10"));
        _plotRepository.ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(true);
        _applicationFertilizerRepository
            .GetRestrictiveByPlotAsync(PlotId, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns(restrictiveInput);

        var command = new CreateHarvestOrderCommandBuilder()
            .WithPlotId(PlotId)
            .WithGangId(GangId)
            .WithDateStart(new DateOnly(2026, 12, 12))
            .Build();

        var exception = await Should.ThrowAsync<RestrictiveInputFoundException>(() =>
            CreateHandler().Handle(command, CancellationToken.None));

        exception.Code.ShouldBe("RESTRICTIVE_INPUT_FOUND");
        exception.RestrictiveInputDetail.ApplicationFertilizerId.ShouldBe(restrictiveInput.ApplicationFertilizerId);
        exception.RestrictiveInputDetail.FertilizerProductName.ShouldBe("Fertilizante Foliar");
        exception.RestrictiveInputDetail.TypeFertilizer.ShouldBe(TypeFertilizer.Foliar);
        exception.RestrictiveInputDetail.DaysGracePeriod.ShouldBe(5);
        exception.RestrictiveInputDetail.DateTimeFinishGracePeriod
            .ShouldBe(ToLocal(DateOnly.Parse("2026-12-10"), new TimeOnly(10, 0, 0)).AddDays(5));
        exception.RestrictiveInputDetail.RemainingDays.ShouldBe(3);

        await _applicationFertilizerRepository.Received(1)
            .GetRestrictiveByPlotAsync(PlotId, command.DateStart, Arg.Any<CancellationToken>());
        await _gangRepository.DidNotReceiveWithAnyArgs().ExistsByIdAsync(default, default);
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_NoRestrictiveInput_AddsHarvestOrder()
    {
        _plotRepository.ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>())
            .Returns(true);
        _applicationFertilizerRepository
            .GetRestrictiveByPlotAsync(PlotId, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .Returns((RestrictiveInputDetailDto?)null);
        _gangRepository.ExistsByIdAsync(GangId, Arg.Any<CancellationToken>())
            .Returns(true);

        var command = new CreateHarvestOrderCommandBuilder()
            .WithPlotId(PlotId)
            .WithGangId(GangId)
            .WithDateStart(new DateOnly(2026, 12, 20))
            .Build();

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        await _applicationFertilizerRepository.Received(1)
            .GetRestrictiveByPlotAsync(PlotId, command.DateStart, Arg.Any<CancellationToken>());
        await _harvestOrderRepository.Received(1).AddAsync(
            Arg.Is<HarvestOrder>(order => order.PlotId == PlotId && order.GangId == GangId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownGang_ThrowsNotFoundAndDoesNotAdd()
    {
        SetupSuccessfulDependencies();
        _gangRepository.ExistsByIdAsync(GangId, Arg.Any<CancellationToken>())
            .Returns(false);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(
                new CreateHarvestOrderCommandBuilder().WithPlotId(PlotId).WithGangId(GangId).Build(),
                CancellationToken.None));

        exception.Code.ShouldBe("GANG_NOT_FOUND");
        await _harvestOrderRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    private RestrictiveInputDetailDto CreateRestrictiveInputDto(DateOnly dateApplyAt)
    {
        return new RestrictiveInputDetailDto(
            Guid.NewGuid(),
            "Fertilizante Foliar",
            TypeFertilizer.Foliar,
            DateTimeOffset.Now,
            5,
            ToLocal(DateOnly.Parse("2026-12-10"), new TimeOnly(10, 0, 0)).AddDays(5),
            3);
    }

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}
