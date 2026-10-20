using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;

public sealed class ListVehicleRemindersInputValidator : AbstractValidator<ListVehicleRemindersInput>
{
    public ListVehicleRemindersInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
