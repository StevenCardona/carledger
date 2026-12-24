using CarLedger.Application.Dashboard;
using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.People;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.ListVehicles;

/// <summary>
/// The user's vehicles, newest first, paged in SQL.
/// </summary>
public class ListVehiclesUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<OdometerReading> odometerReadings,
    IReadOnlyRepository<DriverAssignment> assignments,
    VehicleFiguresReader figuresReader)
{
    private const int MaxPageSize = 50;

    public async Task<Result<PagedOutput<VehicleListItemOutput>>> ExecuteAsync(Guid actorId, ListVehiclesInput input, CancellationToken cancellationToken)
    {
        MonthPeriod? month = MonthPeriod.Parse(input.Month);
        if (month is null)
        {
            return Result<PagedOutput<VehicleListItemOutput>>.Failure(DashboardErrors.InvalidMonth());
        }

        int page = Math.Max(input.Page, 1);
        int pageSize = Math.Clamp(input.PageSize, 1, MaxPageSize);
        VehicleStatus status = input.Status ?? VehicleStatus.Active;

        IQueryable<Vehicle> query = vehicles.Query()
            .Where(vehicle => vehicle.UserId == actorId)
            .Where(vehicle => vehicle.Status == status);
        if (input.Type is not null)
        {
            query = query.Where(vehicle => vehicle.Type == input.Type);
        }

        int total = await query.CountAsync(cancellationToken);

        List<VehicleListItemOutput> items = await query
            .OrderByDescending(vehicle => vehicle.CreatedAt)
            .ThenBy(vehicle => vehicle.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(vehicle => new VehicleListItemOutput(
                vehicle.Id,
                vehicle.MakeName,
                vehicle.LineName,
                vehicle.Year,
                vehicle.Plate,
                vehicle.RegistrationMunicipality!.Name,
                vehicle.Type,
                vehicle.Service,
                vehicle.Modalities
                    .Where(modality => modality.ValidTo == null)
                    .Select(modality => (Modality?)modality.Modality)
                    .FirstOrDefault(),
                odometerReadings.Query()
                    .Where(reading => reading.VehicleId == vehicle.Id)
                    .OrderByDescending(reading => reading.ReadingDate)
                    .ThenByDescending(reading => reading.CreatedAt)
                    .Select(reading => (int?)reading.Km)
                    .FirstOrDefault(),
                vehicle.Status,
                vehicle.IsInUserName,
                vehicle.Photos
                    .Where(photo => photo.IsCover)
                    .Select(photo => (Guid?)photo.Id)
                    .FirstOrDefault(),
                vehicle.Photos
                    .OrderBy(photo => photo.SortOrder)
                    .Select(photo => photo.Id)
                    .ToList(),
                new List<VehicleAssignedPersonOutput>()))
            .ToListAsync(cancellationToken);

        List<Guid> vehicleIds = items.Select(item => item.Id).ToList();
        Dictionary<Guid, List<VehicleAssignedPersonOutput>> assignedPeople =
            await AssignmentLookup.CurrentByVehicleAsync(assignments, vehicleIds, cancellationToken);
        Dictionary<Guid, Modality?> modalities = items.ToDictionary(item => item.Id, item => item.Modality);
        Dictionary<Guid, VehicleFiguresOutput> figures = await figuresReader.ReadAsync(actorId, modalities, month, cancellationToken);
        List<VehicleListItemOutput> itemsWithPeople = items
            .Select(item => item with
            {
                AssignedPeople = assignedPeople.GetValueOrDefault(item.Id) ?? [],
                Figures = figures.GetValueOrDefault(item.Id)
            })
            .ToList();

        PagedOutput<VehicleListItemOutput> output = new(itemsWithPeople, page, pageSize, total);

        return Result<PagedOutput<VehicleListItemOutput>>.Success(output);
    }
}
