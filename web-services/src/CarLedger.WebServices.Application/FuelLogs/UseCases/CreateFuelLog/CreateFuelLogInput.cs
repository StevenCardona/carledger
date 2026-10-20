namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public sealed class CreateFuelLogInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public DateOnly Date { get; set; }

    public int Odometer { get; set; }

    public decimal Gallons { get; set; }

    public decimal PricePerGallon { get; set; }

    public bool IsFullTank { get; set; }

    public required string FuelType { get; set; }
}
