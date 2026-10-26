using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;

namespace CarLedger.WebServices.Application.Expenses.Models;

internal static class ExpenseMapper
{
    public static ExpenseItem ToItem(
        Expense expense,
        ExpenseCategory category,
        MaintenanceRecord? maintenance,
        IReadOnlyList<MaintenanceItem> items) =>
        new()
        {
            Id = expense.Id,
            VehicleId = expense.VehicleId,
            CategoryId = expense.CategoryId,
            ConceptCode = expense.ConceptCode,
            CategoryCode = category.Code,
            CategoryName = category.Name,
            Amount = expense.Amount.Amount,
            Currency = expense.Amount.Currency,
            Date = expense.EventDate,
            Odometer = expense.Odometer,
            Description = expense.Description,
            ProviderName = expense.ProviderName,
            PaymentMethod = expense.PaymentMethod,
            AttachmentId = expense.AttachmentId,
            IsCorrective = expense.IsCorrective,
            PolicyId = expense.PolicyId,
            Maintenance = maintenance is null
                ? null
                : new ExpenseMaintenanceItem
                {
                    Type = maintenance.MaintenanceType,
                    Notes = maintenance.Notes,
                    Items = items
                        .Select(item => new ExpenseMaintenanceLineItem
                        {
                            ItemType = item.ItemType,
                            Description = item.Description,
                            Quantity = item.Quantity,
                            UnitPrice = item.UnitPrice.Amount,
                            Currency = item.UnitPrice.Currency
                        })
                        .ToArray()
                }
        };
}
