using CarLedger.WebServices.Application.Incomes.Models;

namespace CarLedger.WebServices.Application.Incomes.UseCases.UpdateIncome;

public sealed class UpdateIncomeOutput
{
    public required IncomeItem Income { get; init; }
}
