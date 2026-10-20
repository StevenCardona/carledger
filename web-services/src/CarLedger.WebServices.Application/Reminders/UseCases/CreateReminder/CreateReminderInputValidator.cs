using CarLedger.WebServices.Application.Reminders.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.CreateReminder;

public sealed class CreateReminderInputValidator : AbstractValidator<CreateReminderInput>
{
    public CreateReminderInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new ReminderTriggerFieldsValidator());
    }
}
