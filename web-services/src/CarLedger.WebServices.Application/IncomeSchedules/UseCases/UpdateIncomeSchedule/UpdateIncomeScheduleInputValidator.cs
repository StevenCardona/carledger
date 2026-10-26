using CarLedger.WebServices.Application.IncomeSchedules.Validation;
using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.UpdateIncomeSchedule;

public sealed class UpdateIncomeScheduleInputValidator : AbstractValidator<UpdateIncomeScheduleInput>
{
    public UpdateIncomeScheduleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ScheduleId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(IncomeScheduleStatuses.IsValid)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithErrorCode("SCHEDULE_STATUS_INVALID")
            .WithMessage("El estado debe ser active o stopped.");
        Include(new IncomeScheduleWritableFieldsValidator());
    }
}