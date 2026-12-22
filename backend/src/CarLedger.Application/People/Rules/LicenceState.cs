using CarLedger.Application.Shared.Alerts;

namespace CarLedger.Application.People.Rules;

/// <summary>
/// The most urgent state of a licence and the date that causes it.
/// </summary>
public record LicenceState(ObligationStatus Status, DateOnly? NextExpiry);
