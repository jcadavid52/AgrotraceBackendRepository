using AgroTrace.Application.Features.Samples.CreateSampleItem;
using AgroTrace.Tests.Builders;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class CreateSampleItemValidatorTests
{
    private readonly CreateSampleItemValidator _validator = new();

    [Fact]
    public async Task ValidName_IsValid()
    {
        var result = await _validator.ValidateAsync(new CreateSampleItemCommandBuilder().WithName("Válido").Build());

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyName_IsInvalid(string name)
    {
        var result = await _validator.ValidateAsync(new CreateSampleItemCommandBuilder().WithName(name).Build());

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(CreateSampleItemCommand.Name));
    }

    [Fact]
    public async Task NameLongerThan200Characters_IsInvalid()
    {
        var result = await _validator.ValidateAsync(
            new CreateSampleItemCommandBuilder().WithName(new string('a', 201)).Build());

        result.IsValid.ShouldBeFalse();
    }
}
