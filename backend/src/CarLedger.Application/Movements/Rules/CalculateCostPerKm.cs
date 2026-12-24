namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Cost per km of a period (KB §11): what was spent divided by the km driven; none without km.
/// </summary>
public static class CalculateCostPerKm
{
    public static decimal? For(decimal spent, int km)
    {
        if (km <= 0)
        {
            return null;
        }

        decimal costPerKm = Math.Round(spent / km, 0);

        return costPerKm;
    }
}
