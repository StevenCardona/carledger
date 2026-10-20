namespace CarLedger.WebServices.Application.Expenses.Models;

public sealed class ExpenseMaintenanceInput
{
    public required string Type { get; set; }

    public string? Notes { get; set; }

    public List<ExpenseMaintenanceLineInput> Items { get; set; } = [];
}

public sealed class ExpenseMaintenanceLineInput
{
    public required string ItemType { get; set; }

    public required string Description { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public string? Currency { get; set; }
}
