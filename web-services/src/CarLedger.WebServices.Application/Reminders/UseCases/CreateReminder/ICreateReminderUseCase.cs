using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Reminders.UseCases.CreateReminder;

public interface ICreateReminderUseCase
{
    Task<Result<CreateReminderOutput>> ExecuteAsync(
        CreateReminderInput input,
        CancellationToken cancellationToken);
}
