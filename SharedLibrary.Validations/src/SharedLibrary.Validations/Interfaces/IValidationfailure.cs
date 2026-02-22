namespace QuVian.SharedLibrary.Validations.Interfaces;

public interface IValidationFailure
{
    /// <inheritdoc cref="IValidationFailure" />
    string PropertyName { get; set; }

    /// <inheritdoc cref="IValidationFailure" />
    string ErrorMessage { get; set; }

    /// <inheritdoc cref="IValidationFailure" />
    object AttemptedValue { get; set; }

    /// <inheritdoc cref="IValidationFailure" />
    object CustomState { get; set; }

    /// <inheritdoc cref="IValidationFailure" />
    int Severity { get; set; }

    /// <inheritdoc cref="IValidationFailure" />
    string ErrorCode { get; set; }

    /// <inheritdoc cref="IValidationFailure" />
    IFormattedMessagePlaceholderValues FormattedMessagePlaceholderValues { get; set; }
}