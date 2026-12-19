using CarLedger.WebServices.Application.IncomeSchedules.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.CreateIncomeSchedule;

public sealed class CreateIncomeScheduleInputValidator : AbstractValidator<CreateIncomeScheduleInput>
{
    public CreateIncomeScheduleInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new IncomeScheduleWritableFieldsValidator());
    }
}