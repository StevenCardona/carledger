using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Vehicles;

namespace CarLedger.WebServices.Application.Vehicles;

/// <summary>Shared date/odometer guards for expense, fuel, and income mutations.</summary>
internal static class VehicleEventGuards
{
    public static Message? RejectFutureDate(DateOnly date, string message)
    {
        if (date > ColombiaCalendar.Today())
        {
            return new Message("DATE_IN_FUTURE", message);
        }

        return null;
    }

    public static Message? RejectOdometerRegression(
        int odometer,
        int currentOdometer,
        int? allowIfEquals = null)
    {
        if (allowIfEquals is int previous && odometer == previous)
        {
            return null;
        }

        if (odometer < currentOdometer)
        {
            return new Message(
                "ODOMETER_REGRESSION",
                "Odometer cannot be less than the vehicle current odometer.");
        }

        return null;
    }

    public static Message? RejectOdometerRegression(
        int? odometer,
        int currentOdometer,
        int? allowIfEquals = null)
    {
        if (odometer is null)
        {
            return null;
        }

        if (odometer == allowIfEquals)
        {
            return null;
        }

        return RejectOdometerRegression(odometer.Value, currentOdometer);
    }

    public static bool ApplyOdometerBump(Vehicle vehicle, int odometer)
    {
        if (odometer <= vehicle.CurrentOdometer)
        {
            return false;
        }

        vehicle.CurrentOdometer = odometer;
        return true;
    }

    public static bool ApplyOdometerBump(Vehicle vehicle, int? odometer) =>
        odometer is int value && ApplyOdometerBump(vehicle, value);
}
