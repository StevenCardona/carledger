using CarLedger.WebServices.Application.PendingItems.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CreatePendingItem;

public sealed class CreatePendingItemInputValidator : AbstractValidator<CreatePendingItemInput>
{
    public CreatePendingItemInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        Include(new PendingItemWritableFieldsValidator());
    }
}
