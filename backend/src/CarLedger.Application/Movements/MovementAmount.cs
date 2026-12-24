namespace CarLedger.Application.Movements;

/// <summary>
/// An amount is a whole number of pesos from 1 to 999.999.999 (KB §14).
/// </summary>
public static class MovementAmount
{
    public const decimal Max = 999_999_999m;

    public static bool IsValid(decimal? amount)
    {
        bool isValid = amount is > 0 and <= Max && decimal.Truncate(amount.Value) == amount.Value;

        return isValid;
    }
}
