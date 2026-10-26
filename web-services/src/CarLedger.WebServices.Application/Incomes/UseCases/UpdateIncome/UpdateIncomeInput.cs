using CarLedger.WebServices.Application.Incomes.Validation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.UpdateIncome;

public sealed class UpdateIncomeInput : IIncomeWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid IncomeId { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public DateOnly Date { get; set; }

    /// <summary>Optional (daily, weekly, monthly, contract).</summary>
    public string? Period { get; set; }

    public string? Description { get; set; }

    public Guid? ActivityId { get; set; }

    public int? Odometer { get; set; }
}
