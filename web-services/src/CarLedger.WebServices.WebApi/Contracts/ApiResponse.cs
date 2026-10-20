using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.WebApi.Contracts;

public sealed class ApiResponse
{
    public object? Data { get; init; }

    public IReadOnlyList<ApiMessage> Messages { get; init; } = [];

    public int StatusCode { get; init; }

    public static ApiResponse From(
        object? data,
        IEnumerable<Message>? messages,
        int statusCode) =>
        new()
        {
            Data = data,
            Messages = (messages ?? []).Select(message => new ApiMessage
            {
                Code = message.Code,
                Text = message.Text
            }).ToArray(),
            StatusCode = statusCode
        };

    public static ApiResponse Empty(int statusCode) =>
        From(null, Array.Empty<Message>(), statusCode);
}

public sealed class ApiMessage
{
    public required string Code { get; init; }

    public required string Text { get; init; }
}
