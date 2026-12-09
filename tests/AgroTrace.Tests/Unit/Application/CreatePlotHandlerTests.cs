using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Application.Ports.Out;
using AgroTrace.Domain.Aggregates.Plots;
using AgroTrace.Domain.Aggregates.Plots.Events;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Builders;
using AgroTrace.Tests.Support;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreatePlotHandlerTests
{
    private static readonly Guid FarmId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid CropVarietyId = Guid.Parse("8f6f9c1e-6f4a-4f5a-9b3e-2a1d0c9b8a71");
    private readonly IPlotRepository _plotRepository = Substitute.For<IPlotRepository>();
    private readonly IFarmRepository _farmRepository = Substitute.For<IFarmRepository>();
    private readonly ICropVarietyRepository _cropVarietyRepository = Substitute.For<ICropVarietyRepository>();
    private readonly ICorrelationIdAccessor _correlation = Substitute.For<ICorrelationIdAccessor>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    private CreatePlotHandler CreateHandler() =>
        new(_plotRepository, _farmRepository, _cropVarietyRepository, _clock, _correlation);

    private void SetupSuccessfulDependencies()
    {
        _correlation.CorrelationId.Returns("corr-1");
        _plotRepository.ExistsWithCodeAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(false);
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _cropVarietyRepository.ExistsByIdAsync(CropVarietyId, Arg.Any<CancellationToken>()).Returns(true);
    }

    [Fact]
    public async Task Handle_ValidCommand_TrimsCodeAddsPlotAndReturnsResult()
    {
        SetupSuccessfulDependencies();

        var result = await CreateHandler().Handle(
            new CreatePlotCommandBuilder()
                .WithCode("  PARCELA-001 ")
                .WithFarmId(FarmId)
                .WithCropVarietyId(CropVarietyId)
                .Build(),
            CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        result.Code.ShouldBe("PARCELA-001");
        result.Hectares.ShouldBe(2.5m);
        result.FarmId.ShouldBe(FarmId);
        result.CropVarietyId.ShouldBe(CropVarietyId);
        result.OperativeStatus.ShouldBe(OperativeStatus.Active);

        await _plotRepository.Received(1)
            .ExistsWithCodeAsync("PARCELA-001", Arg.Any<CancellationToken>());

        await _plotRepository.Received(1).AddAsync(
            Arg.Is<Plot>(plot =>
                plot.Id == result.Id
                && plot.Code == "PARCELA-001"
                && plot.Hectares == 2.5m
                && plot.FarmId == FarmId
                && plot.CropVarietyId == CropVarietyId
                && plot.OperativeStatus == OperativeStatus.Active
                && plot.DomainEvents.Count == 1
                && ((PlotCreatedEvent)plot.DomainEvents.Single()).CorrelationId == "corr-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicatedCode_ThrowsConflictAndDoesNotAdd()
    {
        _plotRepository.ExistsWithCodeAsync("PARCELA-001", Arg.Any<CancellationToken>()).Returns(true);
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _cropVarietyRepository.ExistsByIdAsync(CropVarietyId, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<ConflictException>(() =>
            CreateHandler().Handle(new CreatePlotCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("PLOT_CODE_DUPLICATED");
        await _plotRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_UnknownFarm_ThrowsNotFoundAndDoesNotAdd()
    {
        _plotRepository.ExistsWithCodeAsync("PARCELA-001", Arg.Any<CancellationToken>()).Returns(false);
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(false);
        _cropVarietyRepository.ExistsByIdAsync(CropVarietyId, Arg.Any<CancellationToken>()).Returns(true);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(new CreatePlotCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("FARM_NOT_FOUND");
        await _plotRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_UnknownCropVariety_ThrowsNotFoundAndDoesNotAdd()
    {
        _plotRepository.ExistsWithCodeAsync("PARCELA-001", Arg.Any<CancellationToken>()).Returns(false);
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(true);
        _cropVarietyRepository.ExistsByIdAsync(CropVarietyId, Arg.Any<CancellationToken>()).Returns(false);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(new CreatePlotCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("CROP_VARIETY_NOT_FOUND");
        await _plotRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_DuplicatedCodeAndUnknownFarm_PrioritizesConflict()
    {
        _plotRepository.ExistsWithCodeAsync("PARCELA-001", Arg.Any<CancellationToken>()).Returns(true);
        _farmRepository.ExistsByIdAsync(FarmId, Arg.Any<CancellationToken>()).Returns(false);
        _cropVarietyRepository.ExistsByIdAsync(CropVarietyId, Arg.Any<CancellationToken>()).Returns(false);

        var exception = await Should.ThrowAsync<ConflictException>(() =>
            CreateHandler().Handle(new CreatePlotCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("PLOT_CODE_DUPLICATED");
        await _plotRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }
}
