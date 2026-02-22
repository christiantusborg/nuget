using FluentValidation.Results;

namespace QuVian.SharedLibrary.Pipelines.Validations;

/// <summary>
/// Represents a collection of validation failures encountered during the processing
/// of a command within a pipeline. This class stores details of the command,
/// origin, status code, message, and specific validation errors.
/// </summary
public class ValidationFailures : IValidationFailures
{
    /// <summary>
    /// Represents the name of the command associated with the validation failures.
    /// </summary>
    /// <remarks>
    /// This property is typically used to identify the specific command that led to the validation errors.
    /// </remarks>
    public required string Command { get; set; }

    /// <summary>
    /// Represents a dictionary of command-specific values associated with the validation failure.
    /// The key represents the name or identifier of the parameter, and the value provides its corresponding data.
    /// </summary>
    public required Dictionary<string, string> CommandValues { get; set; }

    /// <summary>
    /// Gets or sets the origin of the validation failure, indicating where the failure originated from.
    /// </summary>
    public required string Origin { get; set; }

    /// <summary>
    /// Represents the HTTP status code associated with the result of a validation operation.
    /// </summary>
    /// <remarks>
    /// This property holds the integer value corresponding to the HTTP status code
    /// that indicates the outcome or nature of the validation process.
    /// </remarks>
    public required int HttpStatusCode { get; set; }

    /// <summary>
    /// Represents a descriptive message providing details about the validation failure or process status.
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    /// Represents a collection of validation failures that occur during the execution of a command, typically as a result
    /// of failing to satisfy specified validation rules. This property contains a list of individual validation errors.
    /// </summary>
    public List<FluentValidation.Results.ValidationFailure> Failures { get; set; } = new();
}