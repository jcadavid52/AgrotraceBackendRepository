using AgroTrace.Application.Features.Plots.CreatePlot;
using AgroTrace.Tests.Builders;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreatePlotValidatorTests
{
    private readonly CreatePlotValidator _validator = new();

    [Fact]
    public async Task ValidCommand_IsValid()
    {
        var result = await _validator.ValidateAsync(new CreatePlotCommandBuilder().Build());

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyCode_IsInvalid(string code)
    {
        var result = await _validator.ValidateAsync(new CreatePlotCommandBuilder().WithCode(code).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreatePlotCommand.Code));
    }

    [Fact]
    public async Task CodeLongerThan50Characters_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreatePlotCommandBuilder().WithCode(new string('a', 51)).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreatePlotCommand.Code));
    }

    [Fact]
    public async Task EmptyCropVarietyId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreatePlotCommandBuilder().WithCropVarietyId(Guid.Empty).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreatePlotCommand.CropVarietyId));
    }

    [Fact]
    public async Task EmptyFarmId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreatePlotCommandBuilder().WithFarmId(Guid.Empty).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreatePlotCommand.FarmId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveHectares_IsInvalid(decimal hectares)
    {
        var result = await _validator.ValidateAsync(
            new CreatePlotCommandBuilder().WithHectares(hectares).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreatePlotCommand.Hectares));
    }
}
