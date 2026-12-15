namespace LCR_Application.Common.Results;

/// <summary>The kind of failure a handler reports. The API maps each one to an HTTP status.</summary>
public enum ErrorType
{
    Failure = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3,
    Unauthorized = 4,
    Forbidden = 5,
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

    /// <summary>The caller is not signed in, or the credentials are wrong (HTTP 401).</summary>
    public static Error Unauthorized(string code, string message) => new(code, message, ErrorType.Unauthorized);

    /// <summary>The caller is signed in but may not do this (HTTP 403).</summary>
    public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);

    public static Error Validation(string propertyName, string message) =>
        Validation([new ValidationError(propertyName, message)]);

    public static Error Validation(IReadOnlyList<ValidationError> errors) =>
        new("Validation.Failed", "One or more validation errors occurred.", ErrorType.Validation, errors);
}
