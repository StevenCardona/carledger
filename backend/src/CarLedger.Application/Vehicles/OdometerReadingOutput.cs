using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

public record OdometerReadingOutput(
    Guid Id,
    int Km,
    DateOnly ReadingDate,
    OdometerSource Source,
    bool IsCorrection,
    string? Reason);
