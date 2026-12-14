namespace LCR_Application.Common.Results;

/// <summary>The kind of failure a handler reports. The API maps each one to an HTTP status.</summary>
public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
}

/// <summary>One broken validation rule.</summary>
public sealed record ValidationError(string PropertyName, string Message);

/// <summary>Describes why a use case failed.</summary>
public sealed record Error(
    string Code,
    string Message,
    ErrorType Type,
    IReadOnlyList<ValidationError>? ValidationErrors = null)
{
    /// <summary>The "no error" value carried by a successful result.</summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static Error Failure(string code, string message) => new(code, message, ErrorType.Failure);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);

    public static Error Validation(IReadOnlyList<ValidationError> errors) =>
        new("Validation.Failed", "One or more validation errors occurred.", ErrorType.Validation, errors);
}
