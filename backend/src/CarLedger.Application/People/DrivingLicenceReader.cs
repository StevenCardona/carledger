using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Shared.Results;
using CarLedger.Infrastructure.Ai;

namespace CarLedger.Application.People;

/// <summary>
/// Reads a driving licence from its pictures (KB §5.3, §13).
/// </summary>
public sealed class DrivingLicenceReader(AiJson aiJson, AiSettings aiSettings, PromptSettings promptSettings)
{
    public const string OperationName = "ReadDrivingLicence";

    public const string JsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["holderName", "documentType", "documentNumber", "licenceNumber", "transitAuthority",
            "categories"],
          "properties": {
            "holderName": { "type": ["string", "null"] },
            "documentType": { "type": ["string", "null"] },
            "documentNumber": { "type": ["string", "null"] },
            "licenceNumber": { "type": ["string", "null"] },
            "transitAuthority": { "type": ["string", "null"] },
            "categories": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["category", "expiryDate"],
                "properties": {
                  "category": { "type": ["string", "null"] },
                  "expiryDate": { "type": ["string", "null"] }
                }
              }
            }
          }
        }
        """;

    public async Task<Result<DrivingLicenceReading>> ReadAsync(
        IReadOnlyList<AiImage> images,
        CancellationToken cancellationToken)
    {
        AiJsonRequest request = new(
            OperationName,
            promptSettings.ReadDrivingLicence.SystemPrompt,
            promptSettings.ReadDrivingLicence.UserInstruction,
            images,
            JsonSchema,
            aiSettings.MaxOutputTokens,
            aiSettings.RequestTimeoutSeconds);

        Result<DrivingLicenceReading> result = await aiJson.RequestAsync<DrivingLicenceReading>(
            request,
            promptSettings.Version,
            Validate,
            cancellationToken);

        return result;
    }

    private static string? Validate(DrivingLicenceReading reading)
    {
        string?[] fieldValues = [reading.HolderName, reading.DocumentNumber, reading.LicenceNumber];

        return ReadingProblem.WhenAllEmpty(fieldValues);
    }
}
