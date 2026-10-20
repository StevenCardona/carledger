using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Reminders.UseCases.UpdateReminder;

public interface IUpdateReminderUseCase
{
    Task<Result<UpdateReminderOutput>> ExecuteAsync(
        UpdateReminderInput input,
        CancellationToken cancellationToken);
}
