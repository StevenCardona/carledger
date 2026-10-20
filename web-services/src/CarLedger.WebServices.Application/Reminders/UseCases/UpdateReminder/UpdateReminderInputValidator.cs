using CarLedger.WebServices.Application.Reminders.Validation;
using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;

public sealed class UpdateReminderInputValidator : AbstractValidator<UpdateReminderInput>
{
    public UpdateReminderInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ReminderId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(ReminderStatuses.IsValid)
            .WithErrorCode("STATUS_INVALID")
            .WithMessage("status must be pending, completed, or cancelled.");
        Include(new ReminderTriggerFieldsValidator());
    }
}
