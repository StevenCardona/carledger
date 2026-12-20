using System.Text.Json;
using Anthropic;
using Anthropic.Models.Messages;

namespace CarLedger.Infrastructure.Ai.Anthropic;

/// <summary>
/// Claude through the official Anthropic SDK with structured outputs (JSON schema). The pictures leave the machine.
/// </summary>
public sealed class AnthropicAiProvider(AiSettings aiSettings) : IAiProvider
{
    private readonly AnthropicClient client = new()
    {
        ApiKey = aiSettings.ApiKey!,
        Timeout = TimeSpan.FromSeconds(aiSettings.RequestTimeoutSeconds)
    };

    public AiProviderKind Kind
    {
        get
        {
            return AiProviderKind.Anthropic;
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

        List<ContentBlockParam> userBlocks = [];
        foreach (AiImage image in request.Images)
        {
            userBlocks.Add(new ImageBlockParam
            {
                Source = new Base64ImageSource
                {
                    Data = Convert.ToBase64String(image.Bytes),
                    MediaType = image.MediaType
                }
            });
        }

        userBlocks.Add(new TextBlockParam { Text = request.UserInstruction });

        Dictionary<string, JsonElement> schema =
            JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(request.JsonSchema)!;

        MessageCreateParams parameters = new()
        {
            Model = aiSettings.Model,
            MaxTokens = request.MaxOutputTokens,
            System = request.SystemPrompt,
            Messages = [new UserMessageParam { Content = userBlocks }],
            OutputConfig = new OutputConfig { Format = new JsonOutputFormat { Schema = schema } }
        };

        try
        {
            Message message = await client.Messages.Create(parameters, timeout.Token);

            string json = string.Concat(message.Content.Select(ReadText));

            return json;
        }
        catch (Exception exception) when (exception is not OperationCanceledException
            || !cancellationToken.IsCancellationRequested)
        {
            // The exception carries the HTTP status (401 bad key, 400 no credit, 429, 5xx); the key is never in it.
            throw new AiUnavailableException(
                $"Anthropic request failed: {exception.GetType().Name} {exception.Message}",
                exception);
        }
    }

    private static string ReadText(ContentBlock block)
    {
        if (block.TryPickText(out TextBlock? textBlock))
        {
            return textBlock.Text;
        }

        return string.Empty;
    }
}
