using FluentValidation;

namespace AgroTrace.Application.Features.HarvestsOrders.RegisterHarvestCollection
{
    public sealed class RegisterHarvestCollectionValidator : AbstractValidator<RegisterHarvestCollectionCommand>
    {
        public RegisterHarvestCollectionValidator()
        {
            RuleFor(command => command.HarvestOrderId).NotEmpty();
            RuleFor(command => command.OperatorId).NotEmpty();
            RuleFor(command => command.QuantityCrates).GreaterThan(0);
            RuleFor(command => command.WeightKilograms).GreaterThan(0);
            RuleFor(command => command.DateCollection).NotEqual(default(DateOnly));
        }
    }
}
