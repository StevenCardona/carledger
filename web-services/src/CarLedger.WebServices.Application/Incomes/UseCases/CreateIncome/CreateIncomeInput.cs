using CarLedger.WebServices.Application.Incomes.Validation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;

public sealed class CreateIncomeInput : IIncomeWritableFields
{
    /// <summary>Set by the API from the JWT; not accepted from the client body.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Set by the API from the route.</summary>
    public Guid VehicleId { get; set; }

    public decimal Amount { get; set; }

    public string? Currency { get; set; }

    public DateOnly Date { get; set; }

    /// <summary>Optional (daily, weekly, monthly, contract).</summary>
    public string? Period { get; set; }

    public string? Description { get; set; }

    public Guid? ActivityId { get; set; }

    public int? Odometer { get; set; }
}
