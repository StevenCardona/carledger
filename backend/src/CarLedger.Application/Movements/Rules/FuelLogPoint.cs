using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// What the km per gallon needs of a fuel log.
/// </summary>
public record FuelLogPoint(Guid Id, int Km, decimal Quantity, FuelUnit Unit, bool IsFullTank);
