namespace CarLedger.Application.Movements;

/// <summary>
/// A month's sum, as the database groups it.
/// </summary>
public class MonthTotal
{
    public int Year { get; set; }

    public int Month { get; set; }

    public decimal Total { get; set; }
}
