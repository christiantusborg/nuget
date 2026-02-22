using System.Diagnostics.CodeAnalysis;

namespace QuVian.SharedLibrary.Pipelines.Validations;

/// <summary>
/// Represents the structure for validation failure details.
/// </summary>
[SuppressMessage("ReSharper", "UnusedMember.Global")]
[SuppressMessage("ReSharper", "InconsistentNaming")]
public interface IValidationFailure
{
    /// <summary>
    /// Gets or sets the name of the property that caused the validation failure.
    /// </summary>
    string PropertyName { get; set; }

    /// <summary>
    /// Gets or sets the error message associated with a validation failure.
    /// </summary>
    /// <remarks>
    /// This property provides a description of the validation error encountered. It serves as a communication mechanism
    /// to indicate what went wrong during validation processes.
    /// </remarks>
    string ErrorMessage { get; set; }

    /// <summary>
    /// Gets or sets the value that was attempted during the validation process.
    /// </summary>
    /// <remarks>
    /// This property holds the input value that failed validation. It may be useful for logging
    /// or providing detailed error messages, as it captures the specific data that caused the validation failure.
    /// </remarks>
    object AttemptedValue { get; set; }

    /// <summary>
    /// Gets or sets a custom state object associated with the validation failure.
    /// </summary>
    /// <remarks>
    /// This property allows the inclusion of additional user-defined information
    /// about the validation result. It can be utilized to store metadata or supplementary
    /// context specific to the validation failure.
    /// </remarks>
    object CustomState { get; set; }

    /// <summary>
    /// Represents the severity level of a validation failure.
    /// </summary>
    /// <remarks>
    /// This property indicates the significance of the validation issue and can be used to determine how critical the failure is.
    /// </remarks>
    int Severity { get; set; }

    /// <summary>
    /// Gets or sets the error code associated with the validation failure.
    /// </summary>
    /// <remarks>
    /// The error code is a unique identifier that represents the specific type of validation failure.
    /// </remarks>
    string ErrorCode { get; set; }

    /// <summary>
    /// Gets or sets the placeholder values used in the formatted error message for validation failures.
    /// </summary>
    /// <remarks>
    /// This property contains detailed placeholder information such as the property name and property value,
    /// allowing for customized or parameterized error message formatting.
    /// </remarks>
    IFormattedMessagePlaceholderValues FormattedMessagePlaceholderValues { get; set; }
}
