namespace CarLedger.WebServices.Application.PendingItems.Validation;

/// <summary>Shared writable fields for create/update pending item validators.</summary>
public interface IPendingItemWritableFields
{
    string ConceptCode { get; }

    string? Title { get; }

    DateOnly? DueDate { get; }

    int? DueOdometerKm { get; }

    int? RepeatEveryMonths { get; }

    int? RepeatEveryKm { get; }

    decimal? EstimatedAmount { get; }

    int? NotifyDaysBefore { get; }

    int? NotifyKmBefore { get; }

    string? Notes { get; }
}
