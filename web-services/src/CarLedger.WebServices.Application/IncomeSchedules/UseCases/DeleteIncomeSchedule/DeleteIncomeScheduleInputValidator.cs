using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.DeleteIncomeSchedule;

public sealed class DeleteIncomeScheduleInputValidator : AbstractValidator<DeleteIncomeScheduleInput>
{
    public DeleteIncomeScheduleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.ScheduleId).NotEmpty();
    }
}