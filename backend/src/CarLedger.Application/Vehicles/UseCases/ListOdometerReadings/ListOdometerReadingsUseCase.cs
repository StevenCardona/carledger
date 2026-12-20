using CarLedger.Application.Shared.Paging;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Vehicles;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Vehicles.UseCases.ListOdometerReadings;

/// <summary>
/// The readings of a vehicle, newest first, paged in SQL.
/// </summary>
public class ListOdometerReadingsUseCase(
    IReadOnlyRepository<Vehicle> vehicles,
    IReadOnlyRepository<OdometerReading> odometerReadings)
{
    private const int MaxPageSize = 50;

    public async Task<Result<PagedOutput<OdometerReadingOutput>>> ExecuteAsync(
        Guid actorId,
        Guid vehicleId,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        bool isOwnVehicle = await vehicles.AnyAsync(
            vehicle => vehicle.Id == vehicleId && vehicle.UserId == actorId,
            cancellationToken);
        if (!isOwnVehicle)
        {
            return Result<PagedOutput<OdometerReadingOutput>>.Failure(VehicleErrors.NotFound());
        }

        int safePage = Math.Max(page, 1);
        int safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        IQueryable<OdometerReading> query = odometerReadings.Query()
            .Where(reading => reading.VehicleId == vehicleId);

        int total = await query.CountAsync(cancellationToken);

        List<OdometerReadingOutput> items = await query
            .OrderByDescending(reading => reading.ReadingDate)
            .ThenByDescending(reading => reading.CreatedAt)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(reading => new OdometerReadingOutput(
                reading.Id,
                reading.Km,
                reading.ReadingDate,
                reading.Source,
                reading.IsCorrection,
                reading.Reason))
            .ToListAsync(cancellationToken);

        PagedOutput<OdometerReadingOutput> output = new(items, safePage, safePageSize, total);

        return Result<PagedOutput<OdometerReadingOutput>>.Success(output);
    }
}
