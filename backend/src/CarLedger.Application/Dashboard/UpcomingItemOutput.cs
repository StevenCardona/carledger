using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// One Pendientes item. Which fields are filled depends on <see cref="Kind"/>: a document (obligation type), a
/// maintenance (type, date and/or km left), a driver licence (person and category), the end of useful life, or a quota
/// with debt (amount owed and the oldest owed date).
/// </summary>
public record UpcomingItemOutput(
    UpcomingKind Kind,
    ObligationStatus Status,
    DateOnly? DueDate,
    int? RemainingKm,
    Guid? VehicleId,
    string? Plate,
    string? MunicipalityName,
    ServiceType? Service,
    ObligationType? ObligationType,
    Guid? MaintenanceTypeId,
    string? MaintenanceName,
    Guid? PersonId,
    string? PersonName,
    string? LicenceCategory,
    Guid? FixedQuotaId,
    QuotaDirection? QuotaDirection,
    string? CounterpartyName,
    decimal? Amount);
