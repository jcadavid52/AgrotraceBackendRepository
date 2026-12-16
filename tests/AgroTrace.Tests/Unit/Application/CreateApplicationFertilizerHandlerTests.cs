using AgroTrace.Application.Exceptions;
using AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer;
using AgroTrace.Domain.Aggregates.ApplicationsFertilizers;
using AgroTrace.Domain.Aggregates.FertilizerProducts;
using AgroTrace.Domain.Repositories;
using AgroTrace.Tests.Builders;
using NSubstitute;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateApplicationFertilizerHandlerTests
{
    private static readonly Guid PlotId = Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e");
    private static readonly Guid ProductId = Guid.Parse("4f8a2d10-1b3c-4d5e-9f60-1a2b3c4d5e6f");

    private readonly IApplicationFertilizerRepository _applicationRepository = Substitute.For<IApplicationFertilizerRepository>();
    private readonly IFertilizerProductRepository _productRepository = Substitute.For<IFertilizerProductRepository>();
    private readonly IPlotRepository _plotRepository = Substitute.For<IPlotRepository>();

    private CreateApplicationFertilizerHandler CreateHandler() =>
        new(_applicationRepository, _productRepository, _plotRepository);

    [Fact]
    public async Task Handle_ValidCommand_AddsApplicationAndReturnsResult()
    {
        var product = FertilizerProduct.Create("Nutribalance Foliar", TypeFertilizer.Foliar);
        _productRepository.GetByIdAsync(ProductId, Arg.Any<CancellationToken>()).Returns(product);
        _plotRepository.ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>()).Returns(true);

        var command = new CreateApplicationFertilizerCommandBuilder()
            .WithFertilizerProductId(ProductId)
            .WithPlotId(PlotId)
            .Build();
        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.Id.ShouldNotBe(Guid.Empty);
        result.Dose.ShouldBe(command.Dose);
        result.DaysGracePeriod.ShouldBe(5);
        result.DateTimeStartApplyAt.ShouldBe(ToLocal(command.DateApplyAt, command.TimeApplyAt));
        result.DateTimeFinishGracePeriod.ShouldBe(ToLocal(command.DateApplyAt, command.TimeApplyAt).AddDays(5));

        await _applicationRepository.Received(1).AddAsync(
            Arg.Is<ApplicationFertilizer>(application =>
                application.Id == result.Id
                && application.PlotId == PlotId
                && application.FertilizerProductId == ProductId
                && application.Dose == command.Dose
                && application.DaysGracePeriod == 5),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_UnknownProduct_ThrowsNotFoundAndDoesNotAdd()
    {
        _productRepository.GetByIdAsync(Guid.NewGuid(), Arg.Any<CancellationToken>()).Returns((FertilizerProduct?)null);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(new CreateApplicationFertilizerCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("FERTILIZER_PRODUCT_NOT_FOUND");
        await _plotRepository.DidNotReceiveWithAnyArgs().ExistsByIdAsync(default, default);
        await _applicationRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task Handle_UnknownPlot_ThrowsNotFoundAndDoesNotAdd()
    {
        var product = FertilizerProduct.Create("Nutribalance Foliar", TypeFertilizer.Foliar);
        _productRepository.GetByIdAsync(ProductId, Arg.Any<CancellationToken>()).Returns(product);
        _plotRepository.ExistsByIdAsync(PlotId, Arg.Any<CancellationToken>()).Returns(false);

        var exception = await Should.ThrowAsync<NotFoundException>(() =>
            CreateHandler().Handle(new CreateApplicationFertilizerCommandBuilder().Build(), CancellationToken.None));

        exception.Code.ShouldBe("PLOT_NOT_FOUND");
        await _applicationRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    private static DateTimeOffset ToLocal(DateOnly date, TimeOnly time)
    {
        var dateTime = date.ToDateTime(time);
        return new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
    }
}
