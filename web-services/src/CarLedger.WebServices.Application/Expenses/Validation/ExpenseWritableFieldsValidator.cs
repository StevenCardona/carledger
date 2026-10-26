using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Expenses.Validation;

public sealed class ExpenseWritableFieldsValidator : AbstractValidator<IExpenseWritableFields>
{
    public ExpenseWritableFieldsValidator()
    {
        // Fuel aliases pass validation on purpose: the use case answers them with 422.
        RuleFor(x => x.ConceptCode)
            .NotEmpty()
            .WithErrorCode("CONCEPT_REQUIRED")
            .WithMessage("conceptCode is required.")
            .Must(code => ExpenseConceptCodes.IsValid(code) || ExpenseConceptCodes.IsFuel(code))
            .WithErrorCode("CONCEPT_INVALID")
            .WithMessage("conceptCode must be one of: oil_change, maintenance_general, soat, tecnomecanica, vehicle_tax, insurance, other.");
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithErrorCode("AMOUNT_INVALID")
            .WithMessage("Amount must be greater than 0.");
        RuleFor(x => x.Currency).MaximumLength(3).When(x => x.Currency is not null);
        RuleFor(x => x.Odometer)
            .GreaterThanOrEqualTo(0)
            .WithErrorCode("ODOMETER_INVALID")
            .WithMessage("Odometer must be greater than or equal to 0.");
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.ProviderName).MaximumLength(200);
        RuleFor(x => x.PaymentMethod)
            .Must(ExpensePaymentMethods.IsValid)
            .WithErrorCode("PAYMENT_METHOD_INVALID")
            .WithMessage("paymentMethod must be cash, card, transfer, other, or null.");
        RuleFor(x => x.Maintenance!)
            .ChildRules(maintenance =>
            {
                maintenance.RuleFor(m => m.Type)
                    .Must(MaintenanceTypes.IsValid)
                    .WithErrorCode("MAINTENANCE_TYPE_INVALID")
                    .WithMessage("maintenance.type must be preventive or corrective.");
                maintenance.RuleFor(m => m.Notes).MaximumLength(2000);
                maintenance.RuleForEach(m => m.Items).ChildRules(item =>
                {
                    item.RuleFor(i => i.ItemType)
                        .Must(MaintenanceItemTypes.IsValid)
                        .WithErrorCode("MAINTENANCE_ITEM_TYPE_INVALID")
                        .WithMessage("itemType must be labor or part.");
                    item.RuleFor(i => i.Description).NotEmpty().MaximumLength(500);
                    item.RuleFor(i => i.Quantity)
                        .GreaterThan(0)
                        .WithErrorCode("MAINTENANCE_QUANTITY_INVALID");
                    item.RuleFor(i => i.UnitPrice)
                        .GreaterThanOrEqualTo(0)
                        .WithErrorCode("MAINTENANCE_UNIT_PRICE_INVALID");
                });
            })
            .When(x => x.Maintenance is not null);
    }
}
