using CarLedger.WebServices.Application.Incomes.Models;

namespace CarLedger.WebServices.Application.Incomes.UseCases.CreateIncome;

public sealed class CreateIncomeOutput
{
    public required IncomeItem Income { get; init; }
}
