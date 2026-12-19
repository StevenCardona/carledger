using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListVehiclePendingItems;

public sealed class ListVehiclePendingItemsInputValidator : AbstractValidator<ListVehiclePendingItemsInput>
{
    public ListVehiclePendingItemsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Status)
            .Must(status => string.IsNullOrWhiteSpace(status)
                || status.Trim().ToLowerInvariant() == "all"
                || PendingItemStatuses.IsValid(status))
            .WithErrorCode("STATUS_INVALID")
            .WithMessage("status must be pending, done, or all.");
    }
}
