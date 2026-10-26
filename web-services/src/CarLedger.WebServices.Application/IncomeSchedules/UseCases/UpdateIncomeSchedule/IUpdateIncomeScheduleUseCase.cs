using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.IncomeSchedules.UseCases.UpdateIncomeSchedule;

public interface IUpdateIncomeScheduleUseCase
{
    Task<Result<UpdateIncomeScheduleOutput>> ExecuteAsync(
        UpdateIncomeScheduleInput input,
        CancellationToken cancellationToken);
}