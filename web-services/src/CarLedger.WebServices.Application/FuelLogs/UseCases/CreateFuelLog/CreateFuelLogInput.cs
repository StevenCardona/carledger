using CarLedger.WebServices.Application.FuelLogs.Validation;

namespace CarLedger.WebServices.Application.FuelLogs.UseCases.CreateFuelLog;

public sealed class CreateFuelLogInput : IFuelLogWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public DateOnly Date { get; set; }

    public int Odometer { get; set; }

    public decimal Gallons { get; set; }

    /// <summary>Total paid. Preferred input (design UX-07); the price per gallon is derived from it.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Alternative to <see cref="Amount"/>: total = gallons x price per gallon.</summary>
    public decimal? PricePerGallon { get; set; }

    public bool IsFullTank { get; set; }

    /// <summary>Alias of <see cref="IsFullTank"/> ("fullTank" in the design contract).</summary>
    public bool FullTank
    {
        get => IsFullTank;
        set => IsFullTank = value;
    }

    /// <summary>Optional; defaults to <c>regular</c> (design B-04).</summary>
    public string? FuelType { get; set; }

    /// <summary>Optional fuel station provider id (design B-04).</summary>
    public Guid? StationProviderId { get; set; }

    /// <summary>Optional free-text station name; find-or-create as <c>fuel_station</c>.</summary>
    public string? StationProviderName { get; set; }

    /// <summary>Alias of <see cref="StationProviderId"/>.</summary>
    public Guid? ProviderId
    {
        get => StationProviderId;
        set => StationProviderId = value;
    }

    /// <summary>Alias of <see cref="StationProviderName"/>.</summary>
    public string? ProviderName
    {
        get => StationProviderName;
        set => StationProviderName = value;
    }
}
