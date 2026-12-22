using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Shared.Results;
using CarLedger.Infrastructure.Ai;

namespace CarLedger.Application.Shared.Documents;

/// <summary>
/// Reads a cédula de ciudadanía from its pictures (KB §5.1, §13).
/// </summary>
public sealed class IdentityCardReader(AiJson aiJson, AiSettings aiSettings, PromptSettings promptSettings)
{
    public const string OperationName = "ReadIdentityCard";

    public const string JsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["documentNumber", "lastNames", "firstNames", "birthDate"],
          "properties": {
            "documentNumber": { "type": ["string", "null"] },
            "lastNames": { "type": ["string", "null"] },
            "firstNames": { "type": ["string", "null"] },
            "birthDate": { "type": ["string", "null"] }
          }
        }
        """;

    public async Task<Result<IdentityCardReading>> ReadAsync(
        IReadOnlyList<AiImage> images,
        CancellationToken cancellationToken)
    {
        AiJsonRequest request = new(
            OperationName,
            promptSettings.ReadIdentityCard.SystemPrompt,
            promptSettings.ReadIdentityCard.UserInstruction,
            images,
            JsonSchema,
            aiSettings.MaxOutputTokens,
            aiSettings.RequestTimeoutSeconds);

        Result<IdentityCardReading> result = await aiJson.RequestAsync<IdentityCardReading>(
            request,
            promptSettings.Version,
            Validate,
            cancellationToken);

        return result;
    }

    private static string? Validate(IdentityCardReading reading)
    {
        string?[] fieldValues = [reading.DocumentNumber, reading.LastNames, reading.FirstNames];

        return ReadingProblem.WhenAllEmpty(fieldValues);
    }
}
