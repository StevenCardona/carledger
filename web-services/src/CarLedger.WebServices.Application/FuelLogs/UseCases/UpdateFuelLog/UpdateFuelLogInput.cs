using CarLedger.WebServices.Application.FuelLogs.Validation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.UpdateFuelLog;

public sealed class UpdateFuelLogInput : IFuelLogWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid FuelLogId { get; set; }

    public DateOnly Date { get; set; }

    public int Odometer { get; set; }

    public decimal Gallons { get; set; }

    /// <summary>Total paid. The price per gallon is derived (total / gallons).</summary>
    public decimal? Amount { get; set; }

    /// <summary>Alternative to <see cref="Amount"/>.</summary>
    public decimal? PricePerGallon { get; set; }

    public bool IsFullTank { get; set; }

    /// <summary>Alias of <see cref="IsFullTank"/> ("fullTank" in the design contract).</summary>
    public bool FullTank
    {
        get => IsFullTank;
        set => IsFullTank = value;
    }

    /// <summary>Optional; when null the current fuel type is kept.</summary>
    public string? FuelType { get; set; }

    public Guid? StationProviderId { get; set; }

    public string? StationProviderName { get; set; }

    public Guid? ProviderId
    {
        get => StationProviderId;
        set => StationProviderId = value;
    }

    public string? ProviderName
    {
        get => StationProviderName;
        set => StationProviderName = value;
    }
}
