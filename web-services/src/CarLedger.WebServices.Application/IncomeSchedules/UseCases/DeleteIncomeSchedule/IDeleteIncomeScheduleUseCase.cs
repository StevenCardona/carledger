using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.DeleteIncomeSchedule;

public interface IDeleteIncomeScheduleUseCase
{
    Task<Result<DeleteIncomeScheduleOutput>> ExecuteAsync(
        DeleteIncomeScheduleInput input,
        CancellationToken cancellationToken);
}