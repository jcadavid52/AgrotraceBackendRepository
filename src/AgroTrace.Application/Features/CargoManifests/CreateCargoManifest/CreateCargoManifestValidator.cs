using FluentValidation;

namespace AgroTrace.Application.Features.CargoManifests.CreateCargoManifest
{
    public sealed class CreateCargoManifestValidator : AbstractValidator<CreateCargoManifestCommand>
    {
        public CreateCargoManifestValidator()
        {
            RuleFor(command => command.DateScheduledDeparture).NotEqual(default(DateOnly));
            RuleFor(command => command.TimeScheduledDeparture).NotEqual(default(TimeOnly));
            RuleFor(command => command.FarmId).NotEmpty();
            RuleFor(command => command.VehicleId).GreaterThan(0);
            RuleFor(command => command.DriverId).GreaterThan(0);
            RuleFor(command => command.DestinationPlantId).GreaterThan(0);

            RuleFor(command => command.HarvestOrderIds)
                .NotNull()
                .NotEmpty();

            RuleFor(command => command.HarvestOrderIds)
                .Must(ids => ids is null || ids.All(id => id != Guid.Empty))
                .WithMessage("Los identificadores de las órdenes de cosecha son obligatorios.");

            RuleFor(command => command.HarvestOrderIds)
                .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
                .WithMessage("No se permiten órdenes de cosecha duplicadas.")
                .WithErrorCode("HARVEST_ORDER_IDS_DUPLICATED");

            RuleFor(command => command.Observations)
                .MaximumLength(200)
                .Must(observation => observation is null || !string.IsNullOrWhiteSpace(observation))
                .WithMessage("La observación no puede estar vacía o contener solo espacios en blanco.");
        }
    }
}
