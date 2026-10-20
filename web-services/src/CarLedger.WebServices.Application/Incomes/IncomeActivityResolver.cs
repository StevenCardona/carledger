using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;

namespace CarLedger.WebServices.Application.Incomes;

/// <summary>Resolves activity id for create/update income (explicit or current open activity).</summary>
internal static class IncomeActivityResolver
{
    public static async Task<Result<Guid>> ResolveAsync(
        IReadOnlyRepository<VehicleActivity> activityReadRepository,
        Guid vehicleId,
        Guid? activityId,
        CancellationToken cancellationToken)
    {
        if (activityId is not null)
        {
            var activity = await activityReadRepository.GetByIdAsync(
                activityId.Value,
                cancellationToken);
            if (activity is null || activity.VehicleId != vehicleId)
            {
                return Result<Guid>.Failure(
                    ResultStatus.ValidationError,
                    new Message(
                        "ACTIVITY_INVALID",
                        "Activity does not belong to this vehicle."));
            }

            return Result<Guid>.Success(activity.Id);
        }

        var current = await activityReadRepository.ListAsync(
            activity => activity.VehicleId == vehicleId && activity.EndedOn == null,
            cancellationToken);
        var currentActivity = current.FirstOrDefault();
        if (currentActivity is null)
        {
            return Result<Guid>.Failure(
                ResultStatus.ValidationError,
                new Message(
                    "ACTIVITY_NOT_FOUND",
                    "Vehicle has no current activity."));
        }

        return Result<Guid>.Success(currentActivity.Id);
    }
}
