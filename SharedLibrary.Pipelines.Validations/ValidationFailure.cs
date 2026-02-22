namespace QuVian.SharedLibrary.Pipelines.Validations;

/// <summary>
/// Represents a validation failure encountered during a validation process.
/// </summary>
/// <remarks>
/// This class implements the <see cref="IValidationFailure"/> interface and provides details about a specific validation failure.
/// It includes information such as the property name, error message, attempted value, and other context relevant to the failure.
/// </remarks>
public class ValidationFailure : IValidationFailure
{
    /// <summary>
    /// Gets or sets the name of the property that caused the validation failure.
    /// </summary>
    public required string PropertyName { get; set; }

    /// <summary>
    /// Represents the error message associated with a validation failure.
    /// </summary>
    /// <remarks>
    /// This property contains a descriptive message explaining the reason for the validation failure.
    /// </remarks>
    public required string ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the value that was attempted to be assigned to the property.
    /// </summary>
    /// <remarks>
    /// This property holds the value supplied during an operation that was deemed invalid.
    /// It is useful for debugging and providing feedback regarding what input caused
    /// the validation failure.
    /// </remarks>
    public required object AttemptedValue { get; set; }

    /// <summary>
    /// Gets or sets a custom state object that provides additional contextual information
    /// relevant to the validation error. This property can be used to store any
    /// user-defined details or metadata associated with the validation failure.
    /// </summary>
    public required object CustomState { get; set; }

    /// <summary>
    /// Represents the severity level of the validation failure.
    /// This value indicates the significance or impact of the failure.
    /// </summary>
    public required int Severity { get; set; }

    /// <summary>
    /// Gets or sets the error code associated with the validation failure.
    /// </summary>
    /// <remarks>
    /// Represents a unique or descriptive identifier that explains the reason for
    /// the validation failure. This property is useful for categorizing and handling
    /// specific validation errors programmatically.
    /// </remarks>
    public required string ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets the placeholder values used in the formatted validation message.
    /// This property provides access to structured data related to the placeholders
    /// embedded in validation messages, allowing improved formatting and dynamic replacement.
    /// </summary>
    public required IFormattedMessagePlaceholderValues FormattedMessagePlaceholderValues { get; set; }
}