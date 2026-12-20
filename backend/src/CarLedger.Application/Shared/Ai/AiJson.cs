using System.Diagnostics;
using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Infrastructure.Ai;
using Microsoft.Extensions.Logging;

namespace CarLedger.Application.Shared.Ai;

/// <summary>
/// Asks the configured provider for JSON, parses it and checks the business rules, retrying up to
/// <c>Ai:JsonRetries</c> times when the answer is not usable. The same for every provider and every operation.
/// Logs provider, model, operation, prompt version, attempt and duration: never the pictures or the answer.
/// </summary>
public sealed class AiJson(IAiProvider aiProvider, AiSettings aiSettings, ILogger<AiJson> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Calls the provider and returns the parsed value. <c>validate</c> returns why the value is unusable,
    /// or null when it is fine.
    /// </summary>
    public async Task<Result<T>> RequestAsync<T>(
        AiJsonRequest request,
        string promptVersion,
        Func<T, string?> validate,
        CancellationToken cancellationToken)
    {
        int maxAttempts = 1 + aiSettings.JsonRetries;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            string json;

            try
            {
                json = await aiProvider.CompleteJsonAsync(request, cancellationToken);
            }
            catch (AiUnavailableException exception)
            {
                logger.LogError(
                    exception,
                    "AI {Operation} unavailable: {Provider} {Model}, prompt {PromptVersion}, attempt {Attempt}, {Seconds:F1}s.",
                    request.Operation,
                    aiProvider.Kind,
                    aiProvider.Model,
                    promptVersion,
                    attempt,
                    stopwatch.Elapsed.TotalSeconds);

                return Result<T>.Failure(Error.Busy(
                    "ai.unavailable",
                    "No pudimos leer el documento en este momento. Inténtalo de nuevo en un rato."));
            }

            T? value;
            string? problem = TryParse(json, validate, out value);
            if (problem is null)
            {
                logger.LogInformation(
                    "AI {Operation} ok: {Provider} {Model}, prompt {PromptVersion}, attempt {Attempt}, {Seconds:F1}s.",
                    request.Operation,
                    aiProvider.Kind,
                    aiProvider.Model,
                    promptVersion,
                    attempt,
                    stopwatch.Elapsed.TotalSeconds);

                return Result<T>.Success(value!);
            }

            logger.LogWarning(
                "AI {Operation} gave an unusable answer ({Problem}): {Provider} {Model}, prompt {PromptVersion}, attempt {Attempt}/{MaxAttempts}, {Seconds:F1}s.",
                request.Operation,
                problem,
                aiProvider.Kind,
                aiProvider.Model,
                promptVersion,
                attempt,
                maxAttempts,
                stopwatch.Elapsed.TotalSeconds);
        }

        return Result<T>.Failure(Error.Validation(
            "ai.invalid_response",
            "No pudimos leer bien el documento. Prueba con más luz y sin reflejos."));
    }

    private static string? TryParse<T>(string json, Func<T, string?> validate, out T? value)
    {
        value = default;

        try
        {
            value = JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            // Only the position goes to the log, never the content.
            return $"invalid JSON at {exception.Path ?? "root"}";
        }

        if (value is null)
        {
            return "empty answer";
        }

        return validate(value);
    }
}
