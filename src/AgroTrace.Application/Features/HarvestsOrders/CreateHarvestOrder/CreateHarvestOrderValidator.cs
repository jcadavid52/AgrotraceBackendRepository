using FluentValidation;

namespace AgroTrace.Application.Features.HarvestsOrders.CreateHarvestOrder
{
    public sealed class CreateHarvestOrderValidator : AbstractValidator<CreateHarvestOrderCommand>
    {
        public CreateHarvestOrderValidator()
        {
            RuleFor(command => command.PlotId).NotEmpty();
            RuleFor(command => command.GangId).NotEmpty();
            RuleFor(command => command.EstimatedGoalKilograms).GreaterThan(0);
            RuleFor(command => command.DateStart).NotEqual(default(DateOnly));
            RuleFor(command => command.CutType).IsInEnum();
            RuleFor(command => command.Observations)
                .MaximumLength(500)
                .Must(observation => observation is null || !string.IsNullOrWhiteSpace(observation))
                .WithMessage("La observación no puede estar vacía o contener solo espacios en blanco.");
        }
    }
}
