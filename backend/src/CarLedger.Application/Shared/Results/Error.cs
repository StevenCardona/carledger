namespace CarLedger.Application.Shared.Results;

/// <summary>
/// An expected failure of a use case. <see cref="Code"/> is stable (<c>context.reason</c>);
/// <see cref="Detail"/> is Spanish text ready to show to the user. <see cref="Fields"/> carries the list of
/// fields an error is about (for example the differences with a registration card), when there is one.
/// </summary>
public sealed record Error(ErrorType Type, string Code, string Detail, object? Fields = null)
{
    public static Error Validation(string code, string detail)
    {
        return new Error(ErrorType.Validation, code, detail);
    }

    public static Error Validation(string code, string detail, object fields)
    {
        return new Error(ErrorType.Validation, code, detail, fields);
    }

    public static Error NotFound(string code, string detail)
    {
        return new Error(ErrorType.NotFound, code, detail);
    }

    public static Error Conflict(string code, string detail)
    {
        return new Error(ErrorType.Conflict, code, detail);
    }

    public static Error Conflict(string code, string detail, object fields)
    {
        return new Error(ErrorType.Conflict, code, detail, fields);
    }

    public static Error Busy(string code, string detail)
    {
        return new Error(ErrorType.Busy, code, detail);
    }
}
