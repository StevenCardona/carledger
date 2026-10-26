using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.DeletePendingItem;

public sealed class DeletePendingItemInputValidator : AbstractValidator<DeletePendingItemInput>
{
    public DeletePendingItemInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.PendingItemId).NotEmpty();
    }
}
