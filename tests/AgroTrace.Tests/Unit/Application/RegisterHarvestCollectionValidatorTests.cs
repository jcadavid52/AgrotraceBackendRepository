using AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection;
using Shouldly;

namespace AgroTrace.Tests.Unit.Application;

public sealed class RegisterHarvestCollectionValidatorTests
{
    private readonly RegisterHarvestCollectionValidator _validator = new();

    [Fact]
    public async Task ValidCommand_IsValid()
    {
        var result = await _validator.ValidateAsync(NewCommand());

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task EmptyHarvestOrderId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(NewCommand(harvestOrderId: Guid.Empty));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(RegisterHarvestCollectionCommand.HarvestOrderId));
    }

    [Fact]
    public async Task EmptyOperatorId_IsInvalid()
    {
        var result = await _validator.ValidateAsync(NewCommand(operatorId: Guid.Empty));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(RegisterHarvestCollectionCommand.OperatorId));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task NonPositiveQuantityCrates_IsInvalid(int quantityCrates)
    {
        var result = await _validator.ValidateAsync(NewCommand(quantityCrates: quantityCrates));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(RegisterHarvestCollectionCommand.QuantityCrates));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-0.5)]
    public async Task NonPositiveWeightKilograms_IsInvalid(decimal weightKilograms)
    {
        var result = await _validator.ValidateAsync(NewCommand(weightKilograms: weightKilograms));

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(RegisterHarvestCollectionCommand.WeightKilograms));
    }

    [Fact]
    public async Task DefaultDateCollection_IsInvalid()
    {
        var command = NewCommand();
        command = new RegisterHarvestCollectionCommand
        {
            HarvestOrderId = command.HarvestOrderId,
            OperatorId = command.OperatorId,
            QuantityCrates = command.QuantityCrates,
            WeightKilograms = command.WeightKilograms,
            DateCollection = default,
            TimeCollection = command.TimeCollection
        };

        var result = await _validator.ValidateAsync(command);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(error => error.PropertyName == nameof(RegisterHarvestCollectionCommand.DateCollection));
    }

    private static RegisterHarvestCollectionCommand NewCommand(
        Guid? harvestOrderId = null,
        Guid? operatorId = null,
        int? quantityCrates = null,
        decimal? weightKilograms = null) =>
        new()
        {
            HarvestOrderId = harvestOrderId ?? Guid.Parse("3c2b1a09-8f7e-4d6c-b5a4-938271604f5e"),
            OperatorId = operatorId ?? Guid.Parse("9f4a1c2d-3b6e-4a8f-9d2c-1b3a5c7d9e0f"),
            QuantityCrates = quantityCrates ?? 10,
            WeightKilograms = weightKilograms ?? 120.5m,
            DateCollection = new DateOnly(2026, 12, 21),
            TimeCollection = new TimeOnly(9, 30, 0)
        };
}
