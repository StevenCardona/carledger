using CarLedger.Application.Movements.Rules;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Movements;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Movements;

/// <summary>
/// Builds fuel log outputs: driver name, receipt and km per gallon, which needs every fuel log of the vehicle.
/// </summary>
public class FuelLogReader(
    IReadOnlyRepository<FuelLog> fuelLogs,
    IReadOnlyRepository<Attachment> attachments)
{
    public async Task<Dictionary<Guid, FuelLogOutput>> ReadManyAsync(
        Guid vehicleId,
        IReadOnlyCollection<Guid> fuelLogIds,
        CancellationToken cancellationToken)
    {
        if (fuelLogIds.Count == 0)
        {
            return [];
        }

        List<FuelLog> wanted = await fuelLogs.Query()
            .Include(fuelLog => fuelLog.Person)
            .Where(fuelLog => fuelLog.VehicleId == vehicleId && fuelLogIds.Contains(fuelLog.Id))
            .ToListAsync(cancellationToken);

        List<FuelLogPoint> points = await PointsAsync(vehicleId, cancellationToken);
        Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach(points);

        List<Guid> withReceipt = await attachments.Query()
            .Where(attachment => attachment.OwnerType == AttachmentOwnerType.FuelLog && fuelLogIds.Contains(attachment.OwnerId))
            .Select(attachment => attachment.OwnerId)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, FuelLogOutput> outputs = wanted.ToDictionary(
            fuelLog => fuelLog.Id,
            fuelLog => new FuelLogOutput(
                fuelLog.Id,
                fuelLog.VehicleId,
                fuelLog.Date,
                fuelLog.Km,
                fuelLog.Amount,
                fuelLog.Quantity,
                fuelLog.Unit,
                fuelLog.IsFullTank,
                fuelLog.Station,
                fuelLog.PersonId,
                fuelLog.Person?.FullName,
                kmPerUnit.TryGetValue(fuelLog.Id, out decimal value) ? value : null,
                withReceipt.Contains(fuelLog.Id)));

        return outputs;
    }

    public async Task<FuelLogOutput> ReadAsync(Guid vehicleId, Guid fuelLogId, CancellationToken cancellationToken)
    {
        Dictionary<Guid, FuelLogOutput> outputs = await ReadManyAsync(vehicleId, [fuelLogId], cancellationToken);

        return outputs[fuelLogId];
    }

    /// <summary>
    /// Every fuel log of the vehicle as the km per gallon needs it.
    /// </summary>
    public async Task<List<FuelLogPoint>> PointsAsync(Guid vehicleId, CancellationToken cancellationToken)
    {
        List<FuelLogPoint> points = await fuelLogs.Query()
            .Where(fuelLog => fuelLog.VehicleId == vehicleId)
            .Select(fuelLog => new FuelLogPoint(fuelLog.Id, fuelLog.Km, fuelLog.Quantity, fuelLog.Unit, fuelLog.IsFullTank))
            .ToListAsync(cancellationToken);

        return points;
    }
}
