using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.ListVehicleFuelLogs;

public sealed class ListVehicleFuelLogsInputValidator : AbstractValidator<ListVehicleFuelLogsInput>
{
    public ListVehicleFuelLogsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
