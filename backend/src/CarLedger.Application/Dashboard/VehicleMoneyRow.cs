namespace CarLedger.Application.Dashboard;

/// <summary>
/// One row of the money query: a sum per vehicle, month and category (or received). A class with settable
/// properties so EF Core can translate the four sums into one UNION ALL.
/// </summary>
public class VehicleMoneyRow
{
    public Guid VehicleId { get; set; }

    public int Year { get; set; }

    public int Month { get; set; }

    public string? CategoryCode { get; set; }

    public bool IsReceived { get; set; }

    public decimal Amount { get; set; }
}
