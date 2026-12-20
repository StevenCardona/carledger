namespace CarLedger.Application.Shared.Results;

/// <summary>
/// Outcome of a use case that returns no value: success, or one <see cref="Error"/>.
/// </summary>
public class Result
{
    protected Result(Error? error)
    {
        Error = error;
    }

    public Error? Error { get; }

    public bool IsSuccess
    {
        get
        {
            return Error is null;
        }
    }

    public static Result Success()
    {
        return new Result(null);
    }

    public static Result Failure(Error error)
    {
        return new Result(error);
    }
}
