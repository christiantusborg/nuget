using System.Diagnostics.CodeAnalysis;

namespace QuVian.SharedLibrary.Validations.Interfaces;

[SuppressMessage("Usage", "CA2227:Collection properties should be read only")]
public interface IValidationFailures
{
    /// <inheritdoc cref="IValidationFailures" />
    string Command { get; set; }

    /// <inheritdoc cref="IValidationFailures" />
    Dictionary<string, string> CommandValues { get; set; }

    /// <inheritdoc cref="IValidationFailures" />
    string Origin { get; set; }

    /// <inheritdoc cref="IValidationFailures" />
    int HttpStatusCode { get; set; }

    /// <inheritdoc cref="IValidationFailures" />
    string Message { get; set; }

    /// <inheritdoc cref="IValidationFailures" />
    public IValidationFailure[]? ValidationFailures { get; set; }
}