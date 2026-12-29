using CarLedger.Application.Movements.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Dashboard;

/// <summary>
/// The acting user's active vehicles with their current use (KB §3: "Uso personal" is personal, any other modality is
/// a business).
/// </summary>
public class DashboardVehicleReader(IReadOnlyRepository<Vehicle> vehicles)
{
    public async Task<List<DashboardVehicle>> ReadAsync(Guid actorId, Guid? vehicleId, CancellationToken cancellationToken)
    {
        IQueryable<Vehicle> query = vehicles.Query()
            .Where(vehicle => vehicle.UserId == actorId && vehicle.Status == VehicleStatus.Active);
        if (vehicleId is not null)
        {
            query = query.Where(vehicle => vehicle.Id == vehicleId);
        }

        var rows = await query
            .OrderBy(vehicle => vehicle.CreatedAt)
            .Select(vehicle => new
            {
                vehicle.Id,
                vehicle.Plate,
                MunicipalityName = vehicle.RegistrationMunicipality!.Name,
                vehicle.MakeName,
                vehicle.LineName,
                CoverPhotoId = vehicle.Photos
                    .Where(photo => photo.IsCover)
                    .Select(photo => (Guid?)photo.Id)
                    .FirstOrDefault(),
                vehicle.Type,
                vehicle.Service,
                vehicle.CreatedAt,
                Modality = vehicle.Modalities
                    .Where(modality => modality.ValidTo == null)
                    .Select(modality => (Modality?)modality.Modality)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        List<DashboardVehicle> active = rows
            .Select(row => new DashboardVehicle(
                row.Id,
                row.Plate,
                row.MunicipalityName,
                row.MakeName,
                row.LineName,
                row.CoverPhotoId,
                row.Type,
                row.Service,
                row.Modality is null ? VehicleUse.Personal : CalculateMonthlyResult.UseOf(row.Modality.Value),
                DateOnly.FromDateTime(row.CreatedAt.UtcDateTime.AddHours(-5))))
            .ToList();

        return active;
    }
}
