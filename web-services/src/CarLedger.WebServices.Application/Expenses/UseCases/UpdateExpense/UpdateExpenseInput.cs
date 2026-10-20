using CarLedger.WebServices.Application.Expenses.Models;
using CarLedger.WebServices.Application.Expenses.Validation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.UpdateExpense;

public sealed class UpdateExpenseInput : IExpenseWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid ExpenseId { get; set; }

    public required Guid CategoryId { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public DateOnly Date { get; set; }

    public int Odometer { get; set; }

    public string? Description { get; set; }

    public string? ProviderName { get; set; }

    public string? PaymentMethod { get; set; }

    public Guid? AttachmentId { get; set; }

    public ExpenseMaintenanceInput? Maintenance { get; set; }
}
