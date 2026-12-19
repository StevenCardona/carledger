using CarLedger.WebServices.Application.Expenses.Models;

namespace CarLedger.WebServices.Application.Expenses.Validation;

/// <summary>Shared writable fields for create/update expense validators.</summary>
public interface IExpenseWritableFields
{
    /// <summary>One of the seven expense concepts (design §6.3); the category is derived from it.</summary>
    string ConceptCode { get; }

    decimal Amount { get; }

    string? Currency { get; }

    int Odometer { get; }

    string? Description { get; }

    string? ProviderName { get; }

    string? PaymentMethod { get; }

    ExpenseMaintenanceInput? Maintenance { get; }

    /// <summary>
    /// True when the repair was due to a failure (design B-10). A maintenance of type
    /// <c>corrective</c> always implies true.
    /// </summary>
    bool? IsCorrective { get; }

    /// <summary>Optional insurance policy paid by this expense (design B-05).</summary>
    Guid? PolicyId { get; }
}
