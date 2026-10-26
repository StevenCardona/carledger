using CarLedger.WebServices.Application.PendingItems.Models;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Vehicles;

namespace CarLedger.WebServices.Application.Vehicles.Models;

internal static class VehicleMapper
{
    public static VehicleListItem ToListItem(
        Vehicle vehicle,
        VehicleNaming.CatalogNames names,
        string className,
        string classGroup,
        MonthSummaryItem monthSummary,
        VehicleActivity? currentActivity = null,
        int upcomingPendingCount = 0,
        string? photoUrl = null,
        PendingItemItem? nextPending = null,
        string myRole = VehicleMemberRoles.Owner) =>
        new()
        {
            Id = vehicle.Id,
            Plate = vehicle.Plate,
            DisplayName = VehicleNaming.BuildDisplayName(names, vehicle.Plate),
            ModelYear = vehicle.ModelYear,
            MakeName = names.MakeName,
            ModelName = names.ModelName,
            TrimName = names.TrimName,
            ClassName = className,
            ClassGroup = classGroup,
            Status = vehicle.Status,
            Color = vehicle.Color,
            FuelType = vehicle.FuelType,
            PhotoUrl = photoUrl,
            CurrentOdometer = vehicle.CurrentOdometer,
            CurrentActivity = currentActivity is null ? null : ToActivityItem(currentActivity),
            Use = VehicleActivityTypes.UseFor(currentActivity?.ActivityType),
            MyRole = myRole,
            UpcomingPendingCount = upcomingPendingCount,
            NextPending = nextPending,
            MonthSummary = monthSummary
        };

    public static VehicleDetailItem ToDetailItem(
        Vehicle vehicle,
        VehicleNaming.CatalogNames names,
        VehicleActivity? currentActivity,
        VehicleOwnership? activeOwnership,
        MonthSummaryItem? monthSummary = null,
        string? photoUrl = null) =>
        new()
        {
            Id = vehicle.Id,
            TrimId = vehicle.TrimId,
            MakeId = vehicle.MakeId ?? names.MakeId,
            ModelId = vehicle.ModelId ?? names.ModelId,
            Use = VehicleActivityTypes.UseFor(currentActivity?.ActivityType),
            CustomMake = vehicle.CustomMake,
            CustomModel = vehicle.CustomModel,
            ProfileCardDismissedAt = vehicle.ProfileCardDismissedAt,
            VehicleClassId = vehicle.VehicleClassId,
            ServiceTypeId = vehicle.ServiceTypeId,
            Plate = vehicle.Plate,
            DisplayName = VehicleNaming.BuildDisplayName(names, vehicle.Plate),
            MakeName = names.MakeName,
            ModelName = names.ModelName,
            TrimName = names.TrimName,
            Vin = vehicle.Vin,
            EngineNumber = vehicle.EngineNumber,
            ChassisNumber = vehicle.ChassisNumber,
            ModelYear = vehicle.ModelYear,
            Color = vehicle.Color,
            DisplacementCc = vehicle.DisplacementCc,
            EngineCc = vehicle.DisplacementCc,
            Transmission = vehicle.Transmission,
            PreviousOwnersCount = vehicle.PreviousOwnersCount,
            HasGnv = vehicle.HasGnv,
            FuelType = vehicle.FuelType,
            PhotoUrl = photoUrl,
            Capacity = vehicle.Capacity,
            RegistrationCityId = vehicle.RegistrationCityId,
            RegistrationDate = vehicle.RegistrationDate,
            CurrentOdometer = vehicle.CurrentOdometer,
            PurchaseDate = vehicle.PurchaseDate,
            PurchasePriceAmount = vehicle.PurchasePrice?.Amount,
            PurchasePriceCurrency = vehicle.PurchasePrice?.Currency,
            Status = vehicle.Status,
            VerificationStatus = vehicle.VerificationStatus,
            CurrentActivity = currentActivity is null ? null : ToActivityItem(currentActivity),
            ActiveOwnership = activeOwnership is null ? null : ToOwnershipItem(activeOwnership),
            MonthSummary = monthSummary
        };

    public static VehicleActivityItem ToActivityItem(VehicleActivity activity) =>
        new()
        {
            Id = activity.Id,
            VehicleId = activity.VehicleId,
            ActivityType = activity.ActivityType,
            PlatformOrClient = activity.PlatformOrClient,
            StartedOn = activity.StartedOn,
            EndedOn = activity.EndedOn
        };

    public static VehicleOwnershipItem ToOwnershipItem(VehicleOwnership ownership) =>
        new()
        {
            Id = ownership.Id,
            UserId = ownership.UserId,
            StartedOn = ownership.StartedOn,
            EndedOn = ownership.EndedOn
        };
}
