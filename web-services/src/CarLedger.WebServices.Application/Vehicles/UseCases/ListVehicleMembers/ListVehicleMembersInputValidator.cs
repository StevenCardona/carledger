using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.ListVehicleMembers;

public sealed class ListVehicleMembersInputValidator : AbstractValidator<ListVehicleMembersInput>
{
    public ListVehicleMembersInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
