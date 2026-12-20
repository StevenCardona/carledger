using CarLedger.Application.Vehicles.Rules;
using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// Builds a modality row keeping only the extra data its rule asks for (KB §4.2).
/// </summary>
public static class VehicleModalityBuilder
{
    public static VehicleModality Build(Vehicle vehicle, ModalityRule rule, ModalityDetails? sent, DateOnly validFrom)
    {
        ModalityDetails received = sent ?? new ModalityDetails();

        ModalityDetails details = new()
        {
            Platforms = Allowed(rule, "platforms") ? received.Platforms : [],
            Company = Allowed(rule, "company") ? Clean(received.Company) : null,
            InternalNumber = Allowed(rule, "internalNumber") ? Clean(received.InternalNumber) : null,
            OperationCardNumber = Allowed(rule, "operationCardNumber") ? Clean(received.OperationCardNumber) : null,
            Route = Allowed(rule, "route") ? Clean(received.Route) : null,
            Clients = Allowed(rule, "clients") ? received.Clients : []
        };

        VehicleModality modality = new()
        {
            Vehicle = vehicle,
            Modality = rule.Code,
            Details = details,
            ValidFrom = validFrom
        };

        return modality;
    }

    private static bool Allowed(ModalityRule rule, string extraData)
    {
        bool isAllowed = rule.ExtraData.Contains(extraData);

        return isAllowed;
    }

    private static string? Clean(string? value)
    {
        string trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }
}
