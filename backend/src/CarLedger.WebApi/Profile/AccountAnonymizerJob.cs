using CarLedger.Application.Profile;
using CarLedger.Application.Profile.UseCases.AnonymizeDeletedAccounts;
using Microsoft.Extensions.Options;

namespace CarLedger.WebApi.Profile;

/// <summary>
/// The app's background job: every <c>AccountDeletion:CheckIntervalHours</c> it anonymises the accounts deleted longer
/// ago than the retention period. A failed run is logged and retried on the next one.
/// </summary>
public class AccountAnonymizerJob(
    IServiceScopeFactory scopeFactory,
    IOptions<AccountDeletionSettings> settings,
    ILogger<AccountAnonymizerJob> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        TimeSpan interval = TimeSpan.FromHours(settings.Value.CheckIntervalHours);
        using PeriodicTimer timer = new(interval);

        do
        {
            await RunOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunOnceAsync(CancellationToken stoppingToken)
    {
        try
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            AnonymizeDeletedAccountsUseCase useCase = scope.ServiceProvider.GetRequiredService<AnonymizeDeletedAccountsUseCase>();
            int anonymized = await useCase.ExecuteAsync(stoppingToken);
            if (anonymized > 0)
            {
                logger.LogInformation("Anonymised {Count} deleted accounts", anonymized);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "The account anonymisation run failed");
        }
    }
}
