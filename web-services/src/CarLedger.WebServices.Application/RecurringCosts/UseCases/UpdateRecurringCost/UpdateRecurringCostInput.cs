using CarLedger.WebServices.Application.RecurringCosts.Validation;

namespace CarLedger.WebServices.Application.RecurringCosts.UseCases.UpdateRecurringCost;

public sealed class UpdateRecurringCostInput : IRecurringCostWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid RecurringCostId { get; set; }

    public required string Category { get; set; }

    public decimal EstimatedAmount { get; set; }

    public string? Currency { get; set; }

    public DateOnly DueDate { get; set; }

    public required string Frequency { get; set; }
}
