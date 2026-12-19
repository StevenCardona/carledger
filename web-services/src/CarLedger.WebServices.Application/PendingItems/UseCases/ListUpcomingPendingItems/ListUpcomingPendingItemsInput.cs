namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListUpcomingPendingItems;

public sealed class ListUpcomingPendingItemsInput
{
    public const int DefaultLimit = 3;

    public const int MaxLimit = 50;

    /// <summary>Set by the API from the JWT; not accepted from the client.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Optional scope; null means all vehicles of the user.</summary>
    public Guid? VehicleId { get; set; }

    public int? Limit { get; set; }
}
