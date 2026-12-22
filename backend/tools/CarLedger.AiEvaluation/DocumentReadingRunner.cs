using System.Diagnostics;
using System.Text.Json;
using CarLedger.Application.People;
using CarLedger.Application.Profile;
using CarLedger.Application.Shared.Documents;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Infrastructure.Ai;

namespace CarLedger.AiEvaluation;

/// <summary>
/// Runs one document through the reader of its operation and compares every expected field.
/// </summary>
public sealed class DocumentReadingRunner(
    RegistrationCardReader registrationCardReader,
    IdentityCardReader identityCardReader,
    DrivingLicenceReader drivingLicenceReader)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task<DocumentOutcome> RunAsync(
        ExpectedDocument document,
        IReadOnlyList<AiImage> images,
        CancellationToken cancellationToken)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        Result<JsonElement> result = await ReadAsync(document.Operation, images, cancellationToken);
        double seconds = stopwatch.Elapsed.TotalSeconds;

        if (result.Error is not null)
        {
            return new DocumentOutcome
            {
                DocumentName = document.Name,
                Operation = document.Operation,
                Seconds = seconds,
                ErrorCode = result.Error.Code
            };
        }

        Dictionary<string, FieldOutcome> fields = CompareFields(document.Expected, result.Value);

        return new DocumentOutcome
        {
            DocumentName = document.Name,
            Operation = document.Operation,
            Seconds = seconds,
            Fields = fields
        };
    }

    private async Task<Result<JsonElement>> ReadAsync(
        string operation,
        IReadOnlyList<AiImage> images,
        CancellationToken cancellationToken)
    {
        switch (operation)
        {
            case RegistrationCardReader.OperationName:
                Result<RegistrationCardReading> card = await registrationCardReader.ReadAsync(images, cancellationToken);
                return ToJson(card);
            case IdentityCardReader.OperationName:
                Result<IdentityCardReading> identity = await identityCardReader.ReadAsync(images, cancellationToken);
                return ToJson(identity);
            case DrivingLicenceReader.OperationName:
                Result<DrivingLicenceReading> licence = await drivingLicenceReader.ReadAsync(images, cancellationToken);
                return ToJson(licence);
            default:
                throw new NotSupportedException($"Unknown operation '{operation}'.");
        }
    }

    private static Result<JsonElement> ToJson<T>(Result<T> result)
    {
        if (result.Error is not null)
        {
            return Result<JsonElement>.Failure(result.Error);
        }

        JsonElement element = JsonSerializer.SerializeToElement(result.Value, JsonOptions);

        return Result<JsonElement>.Success(element);
    }

    private static Dictionary<string, FieldOutcome> CompareFields(
        Dictionary<string, string?> expectedFields,
        JsonElement reading)
    {
        Dictionary<string, FieldOutcome> outcomes = [];

        foreach (KeyValuePair<string, string?> expectedField in expectedFields)
        {
            string? readValue = null;
            bool hasProperty = reading.TryGetProperty(expectedField.Key, out JsonElement property);
            if (hasProperty && property.ValueKind == JsonValueKind.String)
            {
                readValue = property.GetString();
            }

            bool isCorrect = FieldComparer.AreEqual(expectedField.Value, readValue);
            outcomes[expectedField.Key] = new FieldOutcome(isCorrect, readValue, expectedField.Value);
        }

        return outcomes;
    }
}
