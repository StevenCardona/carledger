using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.ListVehicleIncomeSchedules;

public sealed class ListVehicleIncomeSchedulesInputValidator : AbstractValidator<ListVehicleIncomeSchedulesInput>
{
    public ListVehicleIncomeSchedulesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}