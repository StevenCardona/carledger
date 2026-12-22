using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Result by use (KB §10): Business → Ganancia, or Pérdida when negative; Personal with incomes → Costo neto;
/// Personal without incomes → no result.
/// </summary>
public static class CalculateMonthlyResult
{
    public static MonthlyResult For(VehicleUse use, decimal received, decimal spent)
    {
        decimal leftOver = received - spent;

        if (use == VehicleUse.Business)
        {
            MonthlyResultKind kind = leftOver >= 0 ? MonthlyResultKind.Profit : MonthlyResultKind.Loss;

            return new MonthlyResult(kind, leftOver, Math.Abs(leftOver));
        }

        if (received > 0)
        {
            return new MonthlyResult(MonthlyResultKind.NetCost, leftOver, Math.Max(spent - received, 0));
        }

        return new MonthlyResult(MonthlyResultKind.None, leftOver, 0);
    }

    public static VehicleUse UseOf(Modality modality)
    {
        VehicleUse use = modality == Modality.PersonalUse ? VehicleUse.Personal : VehicleUse.Business;

        return use;
    }
}
