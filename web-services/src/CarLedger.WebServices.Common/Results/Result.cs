namespace CarLedger.WebServices.Common.Results;

public sealed class Result<T>
{
    private Result(T? data, IReadOnlyList<Message> messages, ResultStatus status)
    {
        Data = data;
        Messages = messages;
        Status = status;
    }

    public T? Data { get; }

    public IReadOnlyList<Message> Messages { get; }

    public ResultStatus Status { get; }

    public bool IsSuccess => Status == ResultStatus.Success;

    public static Result<T> Success(T data) =>
        new(data, Array.Empty<Message>(), ResultStatus.Success);

    public static Result<T> Success() =>
        new(default, Array.Empty<Message>(), ResultStatus.Success);

    public static Result<T> Failure(ResultStatus status, params Message[] messages) =>
        new(default, messages, status);

    public static Result<T> Failure(ResultStatus status, IEnumerable<Message> messages) =>
        new(default, messages.ToArray(), status);
}
