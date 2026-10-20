using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;

public sealed class ListVehicleExpensesInputValidator : AbstractValidator<ListVehicleExpensesInput>
{
    public ListVehicleExpensesInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x)
            .Must(x => x.From is null || x.To is null || x.From <= x.To)
            .WithErrorCode("DATE_RANGE_INVALID")
            .WithMessage("from must be less than or equal to to.");
    }
}
