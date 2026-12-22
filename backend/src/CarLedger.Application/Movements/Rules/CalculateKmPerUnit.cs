using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// Km per gallon (or per m³ / kWh) between consecutive full tanks (KB §11): the km since the previous full tank
/// divided by what was put in since then, partial fills included. A log gets a value only when it is a full tank
/// with an earlier full tank of the same unit.
/// </summary>
public static class CalculateKmPerUnit
{
    public static Dictionary<Guid, decimal> ForEach(IEnumerable<FuelLogPoint> fuelLogs)
    {
        Dictionary<Guid, decimal> kmPerUnit = [];

        IEnumerable<IGrouping<FuelUnit, FuelLogPoint>> byUnit = fuelLogs.GroupBy(fuelLog => fuelLog.Unit);
        foreach (IGrouping<FuelUnit, FuelLogPoint> unitLogs in byUnit)
        {
            List<FuelLogPoint> ordered = unitLogs.OrderBy(fuelLog => fuelLog.Km).ToList();
            FuelLogPoint? previousFullTank = null;
            decimal quantitySincePrevious = 0;

            foreach (FuelLogPoint fuelLog in ordered)
            {
                quantitySincePrevious += fuelLog.Quantity;
                if (!fuelLog.IsFullTank)
                {
                    continue;
                }

                if (previousFullTank is not null)
                {
                    int km = fuelLog.Km - previousFullTank.Km;
                    bool canCalculate = km > 0 && quantitySincePrevious > 0;
                    if (canCalculate)
                    {
                        decimal value = Math.Round(km / quantitySincePrevious, 1);
                        kmPerUnit[fuelLog.Id] = value;
                    }
                }

                previousFullTank = fuelLog;
                quantitySincePrevious = 0;
            }
        }

        return kmPerUnit;
    }
}
