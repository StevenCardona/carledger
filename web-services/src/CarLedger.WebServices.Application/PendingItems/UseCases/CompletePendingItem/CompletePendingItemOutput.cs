using CarLedger.WebServices.Application.Expenses.Models;
using CarLedger.WebServices.Application.PendingItems.Models;

namespace CarLedger.WebServices.Application.PendingItems.UseCases.CompletePendingItem;

public sealed class CompletePendingItemOutput
{
    public required PendingItemItem CompletedItem { get; init; }

    /// <summary>Created or linked expense; null when completed without one.</summary>
    public ExpenseItem? Expense { get; init; }

    /// <summary>Next occurrence when the item repeats; null otherwise.</summary>
    public PendingItemItem? NextItem { get; init; }
}
