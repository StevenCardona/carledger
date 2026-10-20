using CarLedger.WebServices.Application.Expenses.Models;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.Domain.ValueObjects;

namespace CarLedger.WebServices.Application.Expenses;

internal static class ExpenseMaintenanceWriter
{
    public static void Add(
        IRepository<MaintenanceRecord> maintenanceRepository,
        IRepository<MaintenanceItem> itemRepository,
        Guid expenseId,
        ExpenseMaintenanceInput maintenance)
    {
        var recordId = Guid.NewGuid();
        maintenanceRepository.Add(new MaintenanceRecord
        {
            Id = recordId,
            ExpenseId = expenseId,
            MaintenanceType = MaintenanceTypes.Normalize(maintenance.Type),
            Notes = NormalizeOptional(maintenance.Notes)
        });

        AddItems(itemRepository, recordId, maintenance.Items);
    }

    public static async Task ReplaceAsync(
        IRepository<MaintenanceRecord> maintenanceRepository,
        IRepository<MaintenanceItem> itemRepository,
        Guid expenseId,
        ExpenseMaintenanceInput? maintenance,
        CancellationToken cancellationToken)
    {
        var existingRecords = await maintenanceRepository.ListAsync(
            record => record.ExpenseId == expenseId,
            cancellationToken);
        var existing = existingRecords.FirstOrDefault();

        if (maintenance is null)
        {
            if (existing is not null)
            {
                await SoftDeleteRecordAsync(
                    maintenanceRepository,
                    itemRepository,
                    existing,
                    cancellationToken);
            }

            return;
        }

        if (existing is null)
        {
            Add(maintenanceRepository, itemRepository, expenseId, maintenance);
            return;
        }

        existing.MaintenanceType = MaintenanceTypes.Normalize(maintenance.Type);
        existing.Notes = NormalizeOptional(maintenance.Notes);
        maintenanceRepository.Update(existing);

        var lines = await itemRepository.ListAsync(
            item => item.MaintenanceRecordId == existing.Id,
            cancellationToken);
        foreach (var line in lines)
        {
            itemRepository.Remove(line);
        }

        AddItems(itemRepository, existing.Id, maintenance.Items);
    }

    public static async Task SoftDeleteForExpenseAsync(
        IRepository<MaintenanceRecord> maintenanceRepository,
        IRepository<MaintenanceItem> itemRepository,
        Guid expenseId,
        CancellationToken cancellationToken)
    {
        var existingRecords = await maintenanceRepository.ListAsync(
            record => record.ExpenseId == expenseId,
            cancellationToken);

        foreach (var record in existingRecords)
        {
            await SoftDeleteRecordAsync(
                maintenanceRepository,
                itemRepository,
                record,
                cancellationToken);
        }
    }

    private static async Task SoftDeleteRecordAsync(
        IRepository<MaintenanceRecord> maintenanceRepository,
        IRepository<MaintenanceItem> itemRepository,
        MaintenanceRecord record,
        CancellationToken cancellationToken)
    {
        var lines = await itemRepository.ListAsync(
            item => item.MaintenanceRecordId == record.Id,
            cancellationToken);
        foreach (var line in lines)
        {
            itemRepository.Remove(line);
        }

        maintenanceRepository.Remove(record);
    }

    private static void AddItems(
        IRepository<MaintenanceItem> itemRepository,
        Guid recordId,
        IEnumerable<ExpenseMaintenanceLineInput> items)
    {
        foreach (var line in items)
        {
            itemRepository.Add(new MaintenanceItem
            {
                Id = Guid.NewGuid(),
                MaintenanceRecordId = recordId,
                ItemType = MaintenanceItemTypes.Normalize(line.ItemType),
                Description = line.Description.Trim(),
                Quantity = line.Quantity,
                UnitPrice = new Money(
                    line.UnitPrice,
                    string.IsNullOrWhiteSpace(line.Currency)
                        ? Money.DefaultCurrency
                        : line.Currency)
            });
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
