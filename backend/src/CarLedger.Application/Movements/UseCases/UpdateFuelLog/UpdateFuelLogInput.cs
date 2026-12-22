using CarLedger.Models.Movements;

namespace CarLedger.Application.Movements.UseCases.UpdateFuelLog;

/// <summary>
/// Changes a fuel log. The km is not here: it became an odometer reading, so a wrong km is fixed by deleting the
/// log and recording it again (or with an odometer correction). Every other field is replaced; no person = none.
/// </summary>
public record UpdateFuelLogInput(
    decimal? Amount,
    decimal? Quantity,
    FuelUnit? Unit,
    bool IsFullTank,
    DateOnly? Date,
    string? Station,
    Guid? PersonId,
    bool AcceptWarnings);
