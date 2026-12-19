using CarLedger.WebServices.Application.Expenses.Models;
using CarLedger.WebServices.Application.Expenses.Validation;

namespace CarLedger.WebServices.Application.Expenses.UseCases.CreateExpense;

public sealed class CreateExpenseInput : IExpenseWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public required string ConceptCode { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public DateOnly Date { get; set; }

    public int Odometer { get; set; }

    public string? Description { get; set; }

    public string? ProviderName { get; set; }

    public string? PaymentMethod { get; set; }

    public Guid? AttachmentId { get; set; }

    public ExpenseMaintenanceInput? Maintenance { get; set; }

    /// <summary>True when the repair was due to a failure (design B-10).</summary>
    public bool? IsCorrective { get; set; }

    /// <summary>Optional insurance policy paid by this expense (design B-05).</summary>
    public Guid? PolicyId { get; set; }
}
