namespace QuVian.SharedLibrary.Basics.SuccessOrFailures.Extensions;

/// <summary>
/// A safe HTTP response DTO that exposes only non-sensitive fields from a failure result.
/// Used to prevent leaking internal command data (including potential PII) into HTTP responses.
/// </summary>
internal sealed class SuccessOrFailureHttpSafeResponse
{
    public string? Message { get; init; }
    public int HttpStatusCode { get; init; }
}
