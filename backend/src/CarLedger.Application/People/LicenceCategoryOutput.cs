using CarLedger.Application.Shared.Alerts;

namespace CarLedger.Application.People;

/// <summary>
/// One category of a person's licence with its state by the user's alert lead days (KB §11).
/// </summary>
public record LicenceCategoryOutput(string Category, DateOnly? ExpiryDate, ObligationStatus Status);
