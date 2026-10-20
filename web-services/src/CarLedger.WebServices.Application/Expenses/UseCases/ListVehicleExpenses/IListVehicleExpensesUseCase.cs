using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Expenses.UseCases.ListVehicleExpenses;

public interface IListVehicleExpensesUseCase
{
    Task<Result<ListVehicleExpensesOutput>> ExecuteAsync(
        ListVehicleExpensesInput input,
        CancellationToken cancellationToken);
}
