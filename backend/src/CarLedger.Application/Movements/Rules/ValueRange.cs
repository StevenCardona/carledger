namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// A normal range, both ends included. A value outside it gets a soft warning.
/// </summary>
public class ValueRange
{
    public decimal Min { get; set; }

    public decimal Max { get; set; }

    public bool Contains(decimal value)
    {
        bool isInside = value >= Min && value <= Max;

        return isInside;
    }
}
