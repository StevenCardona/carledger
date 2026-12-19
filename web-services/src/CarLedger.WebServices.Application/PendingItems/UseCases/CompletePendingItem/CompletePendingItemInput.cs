namespace CarLedger.WebServices.Application.PendingItems.UseCases.CompletePendingItem;

public sealed class CompletePendingItemInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid PendingItemId { get; set; }

    /// <summary>When set, an expense is created with the pending item's concept.</summary>
    public decimal? Amount { get; set; }

    public DateOnly Date { get; set; }

    public int? OdometerKm { get; set; }

    public string? ProviderName { get; set; }

    /// <summary>When set, that expense is linked instead of creating a new one.</summary>
    public Guid? ExistingExpenseId { get; set; }
}
