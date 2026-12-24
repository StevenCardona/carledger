using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// Builds the detail from a vehicle loaded with its municipality and photos, plus its current modality.
/// </summary>
public static class VehicleDetailMapper
{
    public static VehicleDetailOutput From(Vehicle vehicle, VehicleModality? currentModality, int? currentKm, decimal? estimatedValue, decimal? monthlyLegalCost,
        IReadOnlyList<VehicleAssignedPersonOutput> assignedPeople)
    {
        VehiclePhoto? cover = vehicle.Photos.FirstOrDefault(photo => photo.IsCover);
        List<Guid> photoIds = vehicle.Photos
            .OrderBy(photo => photo.SortOrder)
            .Select(photo => photo.Id)
            .ToList();

        VehicleDetailOutput output = new(
            vehicle.Id,
            vehicle.MakeName,
            vehicle.LineName,
            vehicle.Year,
            vehicle.Plate,
            vehicle.RegistrationMunicipality!.Name,
            vehicle.Type,
            vehicle.Service,
            currentModality?.Modality,
            currentModality?.Details,
            currentKm,
            vehicle.Status,
            vehicle.IsInUserName,
            cover?.Id,
            photoIds,
            vehicle.RuntClass,
            vehicle.Fuel,
            vehicle.DisplacementCc,
            vehicle.Color,
            vehicle.BodyType,
            vehicle.Capacity,
            vehicle.Axles,
            vehicle.EngineNumber,
            vehicle.Vin,
            vehicle.SerialNumber,
            vehicle.ChassisNumber,
            vehicle.TransitLicenceNumber,
            vehicle.TransitAuthority,
            vehicle.RegistrationDate,
            vehicle.PurchaseDate,
            vehicle.PurchasePrice,
            vehicle.TaxAppraisal,
            estimatedValue,
            monthlyLegalCost,
            assignedPeople);

        return output;
    }
}
