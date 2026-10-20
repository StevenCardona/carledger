using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleActivities;

public sealed class ListVehicleActivitiesInputValidator : AbstractValidator<ListVehicleActivitiesInput>
{
    public ListVehicleActivitiesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
