using LMKit.Data;
using LMKit.TextGeneration;
using LMKit.TextGeneration.Chat;
using LMKit.TextGeneration.Sampling;

namespace CarLedger.Infrastructure.Ai.LmKit;

/// <summary>
/// Local vision model through LM-Kit. JSON is enforced with a grammar built from the schema, so the model cannot
/// write anything else. Greedy decoding and reasoning off: repeatable and fast enough on a small GPU.
/// </summary>
public sealed class LmKitAiProvider(LmKitModel lmKitModel, AiSettings aiSettings) : IAiProvider
{
    /// <summary>
    /// Room for the system prompt, the instruction and the pictures; the context window is this plus the output budget.
    /// </summary>
    private const int PromptTokenAllowance = 8192;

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
            return aiSettings.Model;
        }
    }

    public async Task<string> CompleteJsonAsync(AiJsonRequest request, CancellationToken cancellationToken)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(request.TimeoutSeconds));

        try
        {
            using Grammar grammar = Grammar.CreateJsonGrammarFromJsonSchema(request.JsonSchema);
            SingleTurnConversation conversation = new(lmKitModel.Model)
            {
                SystemPrompt = request.SystemPrompt,
                SamplingMode = new GreedyDecoding(),
                ReasoningLevel = ReasoningLevel.None,
                MaximumCompletionTokens = request.MaxOutputTokens,
                MaximumContextLength = PromptTokenAllowance + request.MaxOutputTokens,
                Grammar = grammar
            };

            List<Attachment> attachments = CreateAttachments(request.Images);
            ChatHistory.Message message = new(AuthorRole.User, request.UserInstruction, attachments);

            TextGenerationResult result = await conversation.SubmitAsync(message, timeout.Token);

            return result.Completion;
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AiUnavailableException($"LM-Kit did not answer within {request.TimeoutSeconds}s.", exception);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            throw new AiUnavailableException($"LM-Kit failed to generate: {exception.Message}", exception);
        }
    }

    private static List<Attachment> CreateAttachments(IReadOnlyList<AiImage> images)
    {
        List<Attachment> attachments = [];
        for (int index = 0; index < images.Count; index++)
        {
            AiImage image = images[index];
            string extension = image.MediaType == "image/png" ? "png" : "jpg";
            attachments.Add(new Attachment(image.Bytes, $"page-{index + 1}.{extension}"));
        }

        return attachments;
    }
}
