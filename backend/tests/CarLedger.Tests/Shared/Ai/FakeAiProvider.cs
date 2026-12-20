using CarLedger.Infrastructure.Ai;

namespace CarLedger.Tests.Shared.Ai;

/// <summary>
/// Answers with a fixed list of JSON texts, one per call, or throws when told to. No model, no network.
/// </summary>
public sealed class FakeAiProvider(params string[] answers) : IAiProvider
{
    private int callCount;

    public int CallCount
    {
        get
        {
            return callCount;
        }
    }

    public bool ShouldThrowUnavailable { get; set; }

    public AiProviderKind Kind
    {
        get
        {
            return AiProviderKind.LmKit;
        }
    }

    public string Model
    {
        get
        {
            return "fake";
        }
    }

    public Task<string> CompleteJsonAsync(AiJsonRequest request, CancellationToken cancellationToken)
    {
        if (ShouldThrowUnavailable)
        {
            throw new AiUnavailableException("The fake provider is unavailable.");
        }

        int answerIndex = Math.Min(callCount, answers.Length - 1);
        callCount++;

        return Task.FromResult(answers[answerIndex]);
    }
}
