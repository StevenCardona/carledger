using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicles;

public sealed class ListVehiclesInputValidator : AbstractValidator<ListVehiclesInput>
{
    public ListVehiclesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
    }
}
