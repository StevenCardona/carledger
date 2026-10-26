namespace CarLedger.WebServices.Application.Movements.Models;

/// <summary>One row of the movement feed (design section8.2): an expense, a fuel fill-up or an income.</summary>
public sealed class MovementItem
{
    /// <summary>Expense id, fuel log id (for <c>fuel</c>) or income id; matches the edit endpoint of its kind.</summary>
    public required Guid Id { get; init; }

    /// <summary><c>expense</c>, <c>fuel</c> or <c>income</c>.</summary>
    public required string Kind { get; init; }

    public required DateOnly Date { get; init; }

    public required string Title { get; init; }

    public string? ConceptCode { get; init; }

    public string? CategoryCode { get; init; }

    public required decimal Amount { get; init; }

    /// <summary>Negative for expenses and fuel, positive for incomes (design section6.4).</summary>
    public required decimal SignedAmount { get; init; }

    public int? OdometerKm { get; init; }

    public required Guid VehicleId { get; init; }

    public required string VehicleName { get; init; }

    public required string Plate { get; init; }

    public required bool HasAttachment { get; init; }

    /// <summary>For <c>fuel</c> rows: the linked expense id.</summary>
    public Guid? ExpenseId { get; init; }
}