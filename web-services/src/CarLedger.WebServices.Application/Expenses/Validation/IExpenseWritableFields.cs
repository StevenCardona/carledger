using CarLedger.WebServices.Application.Expenses.Models;

namespace CarLedger.WebServices.Application.Expenses.Validation;

/// <summary>Shared writable fields for create/update expense validators.</summary>
public interface IExpenseWritableFields
{
    Guid CategoryId { get; }

    decimal Amount { get; }

    string? Currency { get; }

    int Odometer { get; }

    string? Description { get; }

    string? ProviderName { get; }

    string? PaymentMethod { get; }

    ExpenseMaintenanceInput? Maintenance { get; }
}
