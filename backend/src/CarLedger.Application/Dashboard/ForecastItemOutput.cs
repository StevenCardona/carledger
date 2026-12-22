using CarLedger.Models.Legal;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// A payment due in the window: a document (with its last paid amount or the estimate; null when unknown) or a quota
/// the user pays.
/// </summary>
public record ForecastItemOutput(
    ForecastItemKind Kind,
    DateOnly Date,
    decimal? Amount,
    Guid VehicleId,
    string Plate,
    ObligationType? ObligationType,
    Guid? FixedQuotaId,
    string? CounterpartyName);
