using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Shared.Results;
using CarLedger.Infrastructure.Ai;

namespace CarLedger.Application.Vehicles;

/// <summary>
/// Reads a registration card from its pictures (KB §5.2, §13). The result is only a reading: the server compares
/// it with what the user typed, and the AI never decides whether a vehicle is created.
/// </summary>
public sealed class RegistrationCardReader(AiJson aiJson, AiSettings aiSettings, PromptSettings promptSettings)
{
    public const string OperationName = "ReadRegistrationCard";

    // All properties required and nullable, as strict structured outputs ask for.
    public const string JsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["plate", "brand", "line", "model", "displacementCc", "color", "serviceType", "vehicleClass",
            "bodyType", "fuel", "capacity", "engineNumber", "vin", "serialNumber", "chassisNumber",
            "registrationDate", "transitAuthority", "licenceNumber", "ownerName", "ownerDocumentType",
            "ownerDocumentNumber"],
          "properties": {
            "plate": { "type": ["string", "null"] },
            "brand": { "type": ["string", "null"] },
            "line": { "type": ["string", "null"] },
            "model": { "type": ["string", "null"] },
            "displacementCc": { "type": ["string", "null"] },
            "color": { "type": ["string", "null"] },
            "serviceType": { "type": ["string", "null"] },
            "vehicleClass": { "type": ["string", "null"] },
            "bodyType": { "type": ["string", "null"] },
            "fuel": { "type": ["string", "null"] },
            "capacity": { "type": ["string", "null"] },
            "engineNumber": { "type": ["string", "null"] },
            "vin": { "type": ["string", "null"] },
            "serialNumber": { "type": ["string", "null"] },
            "chassisNumber": { "type": ["string", "null"] },
            "registrationDate": { "type": ["string", "null"] },
            "transitAuthority": { "type": ["string", "null"] },
            "licenceNumber": { "type": ["string", "null"] },
            "ownerName": { "type": ["string", "null"] },
            "ownerDocumentType": { "type": ["string", "null"] },
            "ownerDocumentNumber": { "type": ["string", "null"] }
          }
        }
        """;

    public async Task<Result<RegistrationCardReading>> ReadAsync(
        IReadOnlyList<AiImage> images,
        CancellationToken cancellationToken)
    {
        AiJsonRequest request = new(
            OperationName,
            promptSettings.ReadRegistrationCard.SystemPrompt,
            promptSettings.ReadRegistrationCard.UserInstruction,
            images,
            JsonSchema,
            aiSettings.MaxOutputTokens,
            aiSettings.RequestTimeoutSeconds);

        Result<RegistrationCardReading> result = await aiJson.RequestAsync<RegistrationCardReading>(
            request,
            promptSettings.Version,
            Validate,
            cancellationToken);

        return result;
    }

    private static string? Validate(RegistrationCardReading reading)
    {
        string?[] fieldValues = [reading.Plate, reading.Brand, reading.Line, reading.Model, reading.Vin];

        return ReadingProblem.WhenAllEmpty(fieldValues);
    }
}
