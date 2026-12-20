using CarLedger.Application.Shared.Ai;
using CarLedger.Application.Shared.Results;
using CarLedger.Application.Vehicles;
using CarLedger.Infrastructure.Ai;
using Microsoft.Extensions.Logging.Abstractions;

namespace CarLedger.Tests.Shared.Ai;

public class AiJsonTests
{
    private static readonly AiJsonRequest Request = new(
        "ReadRegistrationCard",
        "system",
        "instruction",
        [],
        RegistrationCardReader.JsonSchema,
        500,
        10);

    [Fact]
    public async Task RequestAsync_WithValidJson_ReturnsTheParsedValue()
    {
        FakeAiProvider provider = new("""{ "plate": "ABC123", "brand": "HONDA" }""");
        AiJson aiJson = CreateAiJson(provider, jsonRetries: 2);

        Result<RegistrationCardReading> result = await aiJson.RequestAsync<RegistrationCardReading>(
            Request,
            "test",
            reading => null,
            CancellationToken.None);

        Assert.Null(result.Error);
        Assert.Equal("ABC123", result.Value!.Plate);
        Assert.Equal(1, provider.CallCount);
    }

    [Fact]
    public async Task RequestAsync_WithUnusableJsonThenValid_RetriesAndSucceeds()
    {
        FakeAiProvider provider = new("not json", """{ "plate": "ABC123" }""");
        AiJson aiJson = CreateAiJson(provider, jsonRetries: 2);

        Result<RegistrationCardReading> result = await aiJson.RequestAsync<RegistrationCardReading>(
            Request,
            "test",
            reading => null,
            CancellationToken.None);

        Assert.Null(result.Error);
        Assert.Equal(2, provider.CallCount);
    }

    [Fact]
    public async Task RequestAsync_WhenEveryAttemptIsUnusable_ReturnsValidationErrorAfterAllAttempts()
    {
        FakeAiProvider provider = new("""{ "plate": null }""");
        AiJson aiJson = CreateAiJson(provider, jsonRetries: 2);

        Result<RegistrationCardReading> result = await aiJson.RequestAsync<RegistrationCardReading>(
            Request,
            "test",
            reading => ReadingProblem.WhenAllEmpty([reading.Plate]),
            CancellationToken.None);

        Assert.Equal(ErrorType.Validation, result.Error!.Type);
        Assert.Equal("ai.invalid_response", result.Error.Code);
        Assert.Equal(3, provider.CallCount);
    }

    [Fact]
    public async Task RequestAsync_WhenProviderIsUnavailable_ReturnsBusyErrorWithoutRetrying()
    {
        FakeAiProvider provider = new("{}") { ShouldThrowUnavailable = true };
        AiJson aiJson = CreateAiJson(provider, jsonRetries: 2);

        Result<RegistrationCardReading> result = await aiJson.RequestAsync<RegistrationCardReading>(
            Request,
            "test",
            reading => null,
            CancellationToken.None);

        Assert.Equal(ErrorType.Busy, result.Error!.Type);
        Assert.Equal("ai.unavailable", result.Error.Code);
        Assert.Equal(0, provider.CallCount);
    }

    private static AiJson CreateAiJson(FakeAiProvider provider, int jsonRetries)
    {
        AiSettings aiSettings = new() { Model = "fake", JsonRetries = jsonRetries };

        return new AiJson(provider, aiSettings, NullLogger<AiJson>.Instance);
    }
}
