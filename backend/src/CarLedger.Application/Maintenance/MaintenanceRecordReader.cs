using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using CarLedger.Models.Maintenance;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Maintenance;

/// <summary>
/// Reads maintenance records with their items, workshop and whether they have a receipt.
/// </summary>
public class MaintenanceRecordReader(
    IReadOnlyRepository<MaintenanceRecord> records,
    IReadOnlyRepository<MaintenanceRecordItem> recordItems,
    IReadOnlyRepository<Attachment> attachments)
{
    public async Task<Dictionary<Guid, MaintenanceRecordOutput>> ReadManyAsync(
        Guid vehicleId,
        IReadOnlyCollection<Guid> recordIds,
        CancellationToken cancellationToken)
    {
        if (recordIds.Count == 0)
        {
            return [];
        }

        List<MaintenanceRecord> wanted = await records.Query()
            .Include(record => record.Workshop)
            .Where(record => record.VehicleId == vehicleId && recordIds.Contains(record.Id))
            .ToListAsync(cancellationToken);

        List<MaintenanceRecordItem> items = await recordItems.Query()
            .Include(item => item.MaintenanceType)
            .Where(item => recordIds.Contains(item.MaintenanceRecordId))
            .ToListAsync(cancellationToken);

        List<Guid> withReceipt = await attachments.Query()
            .Where(attachment => attachment.OwnerType == AttachmentOwnerType.MaintenanceRecord && recordIds.Contains(attachment.OwnerId))
            .Select(attachment => attachment.OwnerId)
            .ToListAsync(cancellationToken);

        Dictionary<Guid, MaintenanceRecordOutput> outputs = wanted.ToDictionary(
            record => record.Id,
            record => new MaintenanceRecordOutput(
                record.Id,
                record.VehicleId,
                record.Date,
                record.Km,
                items
                    .Where(item => item.MaintenanceRecordId == record.Id)
                    .OrderBy(item => item.MaintenanceType!.SortOrder)
                    .Select(item => new MaintenanceRecordItemOutput(
                        item.MaintenanceTypeId,
                        item.MaintenanceType!.Code,
                        item.MaintenanceType.Name,
                        item.OtherDescription))
                    .ToList(),
                record.TotalCost,
                record.PartsCost,
                record.LaborCost,
                record.DurationHours,
                record.IsCorrective,
                record.Note,
                record.WorkshopId,
                record.Workshop?.Name,
                withReceipt.Contains(record.Id)));

        return outputs;
    }

    public async Task<MaintenanceRecordOutput> ReadAsync(Guid vehicleId, Guid recordId, CancellationToken cancellationToken)
    {
        Dictionary<Guid, MaintenanceRecordOutput> outputs = await ReadManyAsync(vehicleId, [recordId], cancellationToken);

        return outputs[recordId];
    }
}
