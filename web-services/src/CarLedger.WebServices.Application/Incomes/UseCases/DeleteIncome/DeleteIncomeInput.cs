namespace CarLedger.WebServices.Application.Incomes.UseCases.DeleteIncome;

public sealed class DeleteIncomeInput
{
    public required string ClerkUserId { get; set; }

    public required Guid IncomeId { get; set; }
}
