using AgroTrace.Application.Features.Farms.CreateFarm;
using AgroTrace.Tests.Builders;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateFarmValidatorTests
{
    private readonly CreateFarmValidator _validator = new();

    [Fact]
    public async Task ValidCommand_IsValid()
    {
        var result = await _validator.ValidateAsync(new CreateFarmCommandBuilder().Build());

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyName_IsInvalid(string name)
    {
        var result = await _validator.ValidateAsync(new CreateFarmCommandBuilder().WithName(name).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateFarmCommand.Name));
    }

    [Fact]
    public async Task NameLongerThan200Characters_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateFarmCommandBuilder().WithName(new string('a', 201)).Build());

        result.IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyCode_IsInvalid(string code)
    {
        var result = await _validator.ValidateAsync(new CreateFarmCommandBuilder().WithCode(code).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateFarmCommand.Code));
    }

    [Fact]
    public async Task MissingLocation_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateFarmCommandBuilder().WithLocation(null!).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateFarmCommand.Location));
    }

    [Theory]
    [InlineData(91)]
    [InlineData(-91)]
    public async Task LatitudeOutOfRange_IsInvalid(double latitude)
    {
        var location = new FarmLocationDto(latitude, -74.1, 2600, "Vereda Chapinero");

        var result = await _validator.ValidateAsync(new CreateFarmCommandBuilder().WithLocation(location).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == "Location.Latitude");
    }

    [Theory]
    [InlineData(181)]
    [InlineData(-181)]
    public async Task LongitudeOutOfRange_IsInvalid(double longitude)
    {
        var location = new FarmLocationDto(4.6, longitude, 2600, "Vereda Chapinero");

        var result = await _validator.ValidateAsync(new CreateFarmCommandBuilder().WithLocation(location).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == "Location.Longitude");
    }

    [Fact]
    public async Task EmptyLocationDescription_IsInvalid()
    {
        var location = new FarmLocationDto(4.6, -74.1, 2600, " ");

        var result = await _validator.ValidateAsync(new CreateFarmCommandBuilder().WithLocation(location).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == "Location.Description");
    }
}
