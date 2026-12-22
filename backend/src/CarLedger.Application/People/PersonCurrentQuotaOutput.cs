using CarLedger.Models.Movements;

namespace CarLedger.Application.People;

/// <summary>
/// The quota a person pays the user now, with today's amount.
/// </summary>
public record PersonCurrentQuotaOutput(Guid FixedQuotaId, Guid VehicleId, string Plate, decimal Amount, QuotaFrequency Frequency);
