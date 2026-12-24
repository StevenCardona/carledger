using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.People;

namespace CarLedger.Application.People;

public record PersonListItemOutput(
    Guid Id,
    string FullName,
    PersonRole Role,
    PersonStatus Status,
    bool IsGenericClient,
    IReadOnlyList<CurrentVehicleOutput> CurrentVehicles,
    ObligationStatus LicenceStatus,
    DateOnly? NextLicenceExpiry,
    PersonCurrentQuotaOutput? CurrentQuota,
    decimal QuotaBalance);
