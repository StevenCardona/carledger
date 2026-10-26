using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.CreateIncomeSchedule;

public interface ICreateIncomeScheduleUseCase
{
    Task<Result<CreateIncomeScheduleOutput>> ExecuteAsync(
        CreateIncomeScheduleInput input,
        CancellationToken cancellationToken);
}