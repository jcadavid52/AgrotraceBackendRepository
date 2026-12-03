using FluentValidation;

namespace AgroTrace.Application.Features.Farms.CreateFarm;

public sealed class CreateFarmValidator : AbstractValidator<CreateFarmCommand>
{
    public CreateFarmValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Code).NotEmpty().MaximumLength(50);
        RuleFor(command => command.Location).NotNull().SetValidator(new FarmLocationValidator());
    }
}

public sealed class FarmLocationValidator : AbstractValidator<FarmLocationDto>
{
    public FarmLocationValidator()
    {
        RuleFor(location => location.Latitude).InclusiveBetween(-90, 90);
        RuleFor(location => location.Longitude).InclusiveBetween(-180, 180);
        RuleFor(location => location.Description).NotEmpty().MaximumLength(500);
    }
}
