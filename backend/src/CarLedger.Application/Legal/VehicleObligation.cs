using CarLedger.Application.Legal.Rules;
using CarLedger.Models.Legal;

namespace CarLedger.Application.Legal;

/// <summary>
/// A document that applies to a vehicle: the winning rule, the stored record (last payment), if any, and its next due date.
/// </summary>
public record VehicleObligation(LegalRule Rule, Obligation? Record, DateOnly? NextDueDate);
