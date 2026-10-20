using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Reminders.UseCases.ListVehicleReminders;

public interface IListVehicleRemindersUseCase
{
    Task<Result<ListVehicleRemindersOutput>> ExecuteAsync(
        ListVehicleRemindersInput input,
        CancellationToken cancellationToken);
}
