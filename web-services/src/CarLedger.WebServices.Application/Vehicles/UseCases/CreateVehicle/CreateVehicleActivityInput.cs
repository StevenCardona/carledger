namespace CarLedger.WebServices.Application.Vehicles.UseCases.CreateVehicle;

public sealed class CreateVehicleActivityInput
{
    public required string ActivityType { get; set; }

    public string? PlatformOrClient { get; set; }

    public required DateOnly StartedOn { get; set; }
}
