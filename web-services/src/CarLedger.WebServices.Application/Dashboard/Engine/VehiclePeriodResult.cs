namespace CarLedger.WebServices.Application.Dashboard.Engine;

/// <summary>Design §6.6 numbers of one vehicle for one period.</summary>
public sealed class VehiclePeriodResult
{
    public required Guid VehicleId { get; init; }

    /// <summary><c>personal</c> or <c>work</c>.</summary>
    public required string Use { get; init; }

    public decimal Expenses { get; init; }

    public decimal Incomes { get; init; }

    /// <summary>Null when personal without incomes in the period.</summary>
    public decimal? Result { get; init; }

    /// <summary><c>profit</c>, <c>netCost</c> or null.</summary>
    public string? ResultKind { get; init; }

    public int Km { get; init; }

    /// <summary>Whole pesos; null when km = 0.</summary>
    public decimal? CostPerKm { get; init; }

    public decimal? KmPerGallon { get; init; }

    public bool KmPerGallonSuspect { get; init; }

    /// <summary>Expense amount by active category code (fuel, maintenance, documents, other).</summary>
    public required IReadOnlyDictionary<string, decimal> ExpensesByCategory { get; init; }
}
