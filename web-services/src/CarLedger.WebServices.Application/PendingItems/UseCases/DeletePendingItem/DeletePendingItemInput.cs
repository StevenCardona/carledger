namespace CarLedger.WebServices.Application.PendingItems.UseCases.DeletePendingItem;

public sealed class DeletePendingItemInput
{
    public required string ClerkUserId { get; set; }

    public required Guid PendingItemId { get; set; }
}
