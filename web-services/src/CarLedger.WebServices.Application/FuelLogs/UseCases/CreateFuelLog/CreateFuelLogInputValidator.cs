using CarLedger.WebServices.Application.FuelLogs.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public sealed class CreateFuelLogInputValidator : AbstractValidator<CreateFuelLogInput>
{
    public CreateFuelLogInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new FuelLogWritableFieldsValidator());
    }
}
