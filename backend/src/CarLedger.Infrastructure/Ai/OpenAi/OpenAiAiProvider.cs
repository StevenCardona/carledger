using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

namespace CarLedger.Infrastructure.Ai.OpenAi;

/// <summary>
/// OpenAI chat completions with structured outputs (strict JSON schema). The pictures leave the machine.
/// </summary>
public sealed class OpenAiAiProvider(AiSettings aiSettings) : IAiProvider
{
    private readonly ChatClient chatClient = new(
        aiSettings.Model,
        new ApiKeyCredential(aiSettings.ApiKey!),
        new OpenAIClientOptions { NetworkTimeout = TimeSpan.FromSeconds(aiSettings.RequestTimeoutSeconds) });

    public AiProviderKind Kind
    {
        get
        {
            return AiProviderKind.OpenAi;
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

        List<ChatMessageContentPart> userParts = [ChatMessageContentPart.CreateTextPart(request.UserInstruction)];
        foreach (AiImage image in request.Images)
        {
            BinaryData imageData = BinaryData.FromBytes(image.Bytes);
            userParts.Add(ChatMessageContentPart.CreateImagePart(imageData, image.MediaType));
        }

        ChatMessage[] messages = [new SystemChatMessage(request.SystemPrompt), new UserChatMessage(userParts)];
        ChatCompletionOptions options = new()
        {
            MaxOutputTokenCount = request.MaxOutputTokens,
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                request.Operation,
                BinaryData.FromString(request.JsonSchema),
                jsonSchemaIsStrict: true)
        };

        try
        {
            ChatCompletion completion = await chatClient.CompleteChatAsync(messages, options, timeout.Token);
            if (completion.Content.Count == 0)
            {
                return string.Empty;
            }

            return completion.Content[0].Text;
        }
        catch (Exception exception) when (exception is not OperationCanceledException
            || !cancellationToken.IsCancellationRequested)
        {
            // The exception carries the HTTP status (401 bad key, 429 quota or no credit, 5xx); the key is never in it.
            throw new AiUnavailableException(
                $"OpenAI request failed: {exception.GetType().Name} {exception.Message}",
                exception);
        }
    }
}
