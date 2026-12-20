using System.Text.Json;
using System.Text.Json.Serialization;

namespace CarLedger.Application.Vehicles.UseCases.UpdateVehicle;

/// <summary>
/// The only data a vehicle lets you change by hand (KB §4.6). A field left out (null) stays as it is. Card data changes
/// only with a new card, so any other field in the body is collected in <see cref="OtherFields"/> and refused.
/// </summary>
public record UpdateVehicleInput(
    DateOnly? PurchaseDate,
    decimal? PurchasePrice,
    decimal? TaxAppraisal)
{
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? OtherFields { get; init; }
}
