using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;

public sealed class UpdateReminderInputValidator : AbstractValidator<UpdateReminderInput>
{
    public UpdateReminderInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ReminderId).NotEmpty();
        RuleFor(x => x.Type)
            .Must(ReminderTypes.IsValid)
            .WithErrorCode("TYPE_INVALID")
            .WithMessage("type must be soat, technomechanical, tax, insurance, oil, or other.");
        RuleFor(x => x.Status)
            .Must(ReminderStatuses.IsValid)
            .WithErrorCode("STATUS_INVALID")
            .WithMessage("status must be pending, completed, or cancelled.");
        RuleFor(x => x)
            .Must(x => x.DueDate is not null || x.DueOdometer is not null)
            .WithErrorCode("TRIGGER_REQUIRED")
            .WithMessage("At least one of dueDate or dueOdometer is required.");
        RuleFor(x => x.DueOdometer)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Due odometer must be greater than or equal to 0.")
            .When(x => x.DueOdometer is not null);
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}
