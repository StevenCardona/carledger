using CarLedger.WebServices.Application.PendingItems.Validation;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.UpdatePendingItem;

public sealed class UpdatePendingItemInputValidator : AbstractValidator<UpdatePendingItemInput>
{
    public UpdatePendingItemInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.PendingItemId).NotEmpty();
        Include(new PendingItemWritableFieldsValidator());
    }
}
