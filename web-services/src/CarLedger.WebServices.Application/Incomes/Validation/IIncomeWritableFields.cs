namespace CarLedger.WebServices.Application.Incomes.Validation;

/// <summary>Shared writable fields for create/update income validators.</summary>
public interface IIncomeWritableFields
{
    decimal Amount { get; }

    string? Currency { get; }

    string? Period { get; }

    string? Description { get; }

    int? Odometer { get; }
}
