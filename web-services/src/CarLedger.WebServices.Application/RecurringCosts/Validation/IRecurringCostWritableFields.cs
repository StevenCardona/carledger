namespace CarLedger.WebServices.Application.RecurringCosts.Validation;

/// <summary>Shared writable fields for create/update recurring-cost validators.</summary>
public interface IRecurringCostWritableFields
{
    string Category { get; }

    decimal EstimatedAmount { get; }

    string? Currency { get; }

    DateOnly DueDate { get; }

    string Frequency { get; }
}
