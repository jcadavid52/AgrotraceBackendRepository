using AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder;
using AgroTrace.Domain.Aggregates.HarvestsOrders;
using AgroTrace.Tests.Builders;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateHarvestOrderValidatorTests
{
    private readonly CreateHarvestOrderValidator _validator = new();

    [Fact]
    public async Task ValidCommand_IsValid()
    {
        var result = await _validator.ValidateAsync(new CreateHarvestOrderCommandBuilder().Build());

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task EmptyPlotId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithPlotId(Guid.Empty).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.PlotId));
    }

    [Fact]
    public async Task EmptyGangId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithGangId(Guid.Empty).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.GangId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveEstimatedGoalKilograms_IsInvalid(decimal estimatedGoalKilograms)
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder()
                .WithEstimatedGoalKilograms(estimatedGoalKilograms)
                .Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.EstimatedGoalKilograms));
    }

    [Fact]
    public async Task DefaultDateStart_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithDateStart(default).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.DateStart));
    }

    [Fact]
    public async Task InvalidCutType_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithCutType((CutType)999).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.CutType));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankObservations_IsInvalid(string observations)
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithObservations(observations).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.Observations));
    }

    [Fact]
    public async Task ObservationsLongerThan500Characters_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithObservations(new string('a', 501)).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateHarvestOrderCommand.Observations));
    }

    [Fact]
    public async Task ObservationsWith500Characters_IsValid()
    {
        var result = await _validator.ValidateAsync(
            new CreateHarvestOrderCommandBuilder().WithObservations(new string('a', 500)).Build());

        result.IsValid.ShouldBeTrue();
    }
}
