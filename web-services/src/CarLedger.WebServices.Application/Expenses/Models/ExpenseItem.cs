namespace CarLedger.WebServices.Application.Expenses.Models;

public sealed class ExpenseItem
{
    public required Guid Id { get; init; }

    public required Guid VehicleId { get; init; }

    public required Guid CategoryId { get; init; }

    public string? ConceptCode { get; init; }

    public required string CategoryCode { get; init; }

    public required string CategoryName { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }

    public required DateOnly Date { get; init; }

    public required int Odometer { get; init; }

    public string? Description { get; init; }

    public string? ProviderName { get; init; }

    public string? PaymentMethod { get; init; }

    public Guid? AttachmentId { get; init; }

    /// <summary>True when a maintenance/repair expense was due to a failure (design B-10).</summary>
    public bool IsCorrective { get; init; }

    public Guid? PolicyId { get; init; }

    public ExpenseMaintenanceItem? Maintenance { get; init; }
}

public sealed class ExpenseMaintenanceItem
{
    public required string Type { get; init; }

    public string? Notes { get; init; }

    public required IReadOnlyList<ExpenseMaintenanceLineItem> Items { get; init; }
}

public sealed class ExpenseMaintenanceLineItem
{
    public required string ItemType { get; init; }

    public required string Description { get; init; }

    public required decimal Quantity { get; init; }

    public required decimal UnitPrice { get; init; }

    public required string Currency { get; init; }
}
