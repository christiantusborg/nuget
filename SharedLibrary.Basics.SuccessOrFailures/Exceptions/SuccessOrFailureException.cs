namespace QuVian.SharedLibrary.Basics.SuccessOrFailures.Exceptions;

/// <summary>
/// Represents structured metadata about a result, an optional message, and an HTTP status code.
/// </summary>
/// <remarks>
/// The <see cref="SuccessOrFailureException"/> class is used to provide structured information, including a custom result,
/// a descriptive message, and an HTTP status code, for scenarios where an operation succeeds or fails in a specific manner.
/// </remarks>
public sealed class SuccessOrFailureException
{
    /// <summary>
    /// Represents structured metadata about a result, an optional message, and an HTTP status code.
    /// This type is particularly useful for scenarios where a standardized
    /// error format along with a status code is required.
    /// </summary>
    public SuccessOrFailureException(object? result, string? message, int statusCode = 400)
    {
        Result = result;
        Message = message;
        HttpStatusCode = statusCode;
    }

    /// <summary>Gets the result object providing contextual information.</summary>
    public object? Result { get; }

    /// <summary>Gets the accompanying message or origin description.</summary>
    public string? Message { get; }

    /// <summary>Gets the HTTP status code representing the nature of the error.</summary>
    public int HttpStatusCode { get; }
}
