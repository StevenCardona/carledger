namespace CarLedger.WebServices.Application.FuelLogs.Validation;

/// <summary>Shared writable fields for create/update fuel log validators.</summary>
public interface IFuelLogWritableFields
{
    int Odometer { get; }

    decimal Gallons { get; }

    decimal? Amount { get; }

    decimal? PricePerGallon { get; }

    string? FuelType { get; }

    Guid? StationProviderId { get; }

    string? StationProviderName { get; }
}
