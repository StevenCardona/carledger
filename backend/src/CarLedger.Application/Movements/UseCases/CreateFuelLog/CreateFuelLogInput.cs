using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.CreateFuelLog;

/// <summary>
/// A new fuel log (KB §7.1). Date defaults to today, IsFullTank to yes and the person to the current main driver.
/// AcceptWarnings saves it in spite of the soft warnings.
/// </summary>
public record CreateFuelLogInput(
    decimal? Amount,
    decimal? Quantity,
    FuelUnit? Unit,
    int? Km,
    bool? IsFullTank,
    DateOnly? Date,
    string? Station,
    Guid? PersonId,
    bool AcceptWarnings);
