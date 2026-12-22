using CarLedger.Application.Legal.Rules;

namespace CarLedger.Application.Legal;

/// <summary>
/// The documents that apply to one vehicle today, with what the rules know about it.
/// </summary>
public record VehicleObligations(Guid VehicleId, LegalVehicleProfile Profile, List<VehicleObligation> Items);
