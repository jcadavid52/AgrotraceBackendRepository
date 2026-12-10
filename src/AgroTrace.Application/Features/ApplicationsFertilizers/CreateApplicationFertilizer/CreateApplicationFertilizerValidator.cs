using FluentValidation;

namespace AgroTrace.Application.Features.ApplicationsFertilizers.CreateApplicationFertilizer
{
    public sealed class CreateApplicationFertilizerValidator : AbstractValidator<CreateApplicationFertilizerCommand>
    {
        public CreateApplicationFertilizerValidator()
        {
            RuleFor(command => command.FertilizerProductId).NotEmpty();
            RuleFor(command => command.PlotId).NotEmpty();
            RuleFor(command => command.Dose).GreaterThan(0);
            RuleFor(command => command.DateApplyAt).NotEqual(default(DateOnly));
            RuleFor(command => command.Observation)
                .MaximumLength(500)
                .Must(observation => observation is null || !string.IsNullOrWhiteSpace(observation))
                .WithMessage("La observación no puede estar vacía o contener solo espacios en blanco.");
        }
    }
}
