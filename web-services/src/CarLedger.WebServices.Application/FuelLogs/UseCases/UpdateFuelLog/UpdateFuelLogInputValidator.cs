using CarLedger.WebServices.Application.FuelLogs.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.UpdateFuelLog;

public sealed class UpdateFuelLogInputValidator : AbstractValidator<UpdateFuelLogInput>
{
    public UpdateFuelLogInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.FuelLogId).NotEmpty();
        Include(new FuelLogWritableFieldsValidator());
    }
}
