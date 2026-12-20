using CarLedger.Application.Vehicles.Rules;

namespace CarLedger.Application.Catalog;

/// <summary>
/// The types and modalities the vehicle form offers (KB §4.1, §4.2). The form shows the modalities whose
/// <c>types</c> include the chosen type and whose <c>service</c> is the card's.
/// </summary>
public record VehicleTypesOutput(IReadOnlyList<VehicleTypeRule> Types, IReadOnlyList<ModalityRule> Modalities);
