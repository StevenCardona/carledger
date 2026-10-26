using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListUpcomingPendingItems;

public sealed class ListUpcomingPendingItemsInputValidator : AbstractValidator<ListUpcomingPendingItemsInput>
{
    public ListUpcomingPendingItemsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Limit)
            .InclusiveBetween(1, ListUpcomingPendingItemsInput.MaxLimit)
            .When(x => x.Limit is not null)
            .WithErrorCode("LIMIT_INVALID")
            .WithMessage($"limit must be between 1 and {ListUpcomingPendingItemsInput.MaxLimit}.");
    }
}
