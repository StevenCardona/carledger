using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.ListVehicleIncomes;

public sealed class ListVehicleIncomesInputValidator : AbstractValidator<ListVehicleIncomesInput>
{
    public ListVehicleIncomesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x)
            .Must(x => x.From is null || x.To is null || x.From <= x.To)
            .WithErrorCode("INVALID_DATE_RANGE")
            .WithMessage("from must be less than or equal to to.");
    }
}
