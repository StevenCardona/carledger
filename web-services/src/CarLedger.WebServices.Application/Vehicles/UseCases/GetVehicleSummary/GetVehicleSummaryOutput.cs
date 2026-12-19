using System.Text.Json.Serialization;
using CarLedger.WebServices.Application.Vehicles.Models;
using CarLedger.WebServices.Application.Vehicles.Summary;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

public sealed class GetVehicleSummaryOutput
{
    /// <summary>Period summary; its <see cref="VehiclePeriodSummary.Health"/> is part of the API payload.</summary>
    public required VehiclePeriodSummary Summary { get; init; }

    /// <summary>Same instance as <see cref="VehiclePeriodSummary.Health"/>; null with under 6 months of history.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VehicleHealthItem? Health { get; init; }
}
