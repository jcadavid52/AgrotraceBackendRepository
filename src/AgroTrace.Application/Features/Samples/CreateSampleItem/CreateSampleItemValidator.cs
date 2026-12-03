using FluentValidation;

namespace AgroTrace.Application.Features.Samples.CreateSampleItem;

public sealed class CreateSampleItemValidator : AbstractValidator<CreateSampleItemCommand>
{
    public CreateSampleItemValidator() => RuleFor(command => command.Name).NotEmpty().MaximumLength(200);
}
