using CarLedger.WebServices.Application.PendingItems.Validation;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.UpdatePendingItem;

public sealed class UpdatePendingItemInput : IPendingItemWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid PendingItemId { get; set; }

    public required string ConceptCode { get; set; }

    public string? Title { get; set; }

    public DateOnly? DueDate { get; set; }

    public int? DueOdometerKm { get; set; }

    public int? RepeatEveryMonths { get; set; }

    public int? RepeatEveryKm { get; set; }

    public decimal? EstimatedAmount { get; set; }

    public int? NotifyDaysBefore { get; set; }

    public int? NotifyKmBefore { get; set; }

    public string? Notes { get; set; }
}
