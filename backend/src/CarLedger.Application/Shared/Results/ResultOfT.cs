namespace CarLedger.Application.Shared.Results;

/// <summary>
/// Outcome of a use case that returns a value: the value, or one <see cref="Error"/>.
/// </summary>
public sealed class Result<T> : Result
{
    private Result(T? value, Error? error) : base(error)
    {
        Value = value;
    }

    public T? Value { get; }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value, null);
    }

    public static new Result<T> Failure(Error error)
    {
        return new Result<T>(default, error);
    }
}
