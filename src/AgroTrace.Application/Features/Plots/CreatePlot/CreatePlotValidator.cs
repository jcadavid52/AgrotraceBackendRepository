using FluentValidation;

namespace AgroTrace.Application.Features.Plots.CreatePlot
{
    public class CreatePlotValidator : AbstractValidator<CreatePlotCommand>
    {
        public CreatePlotValidator()
        {
            RuleFor(command => command.Code).NotEmpty().MaximumLength(50);
            RuleFor(command => command.CropVarietyId).NotEmpty();
            RuleFor(command => command.FarmId).NotEmpty();
            RuleFor(command => command.Hectares).GreaterThan(0);
        }
    }
}
