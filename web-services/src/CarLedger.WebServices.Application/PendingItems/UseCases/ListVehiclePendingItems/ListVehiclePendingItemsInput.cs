namespace CarLedger.WebServices.Application.PendingItems.UseCases.ListVehiclePendingItems;

public sealed class ListVehiclePendingItemsInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    /// <summary><c>pending</c> (default), <c>done</c> or <c>all</c>.</summary>
    public string? Status { get; set; }
}
