using System.Diagnostics.CodeAnalysis;
using FluentValidation.Results;

namespace QuVian.SharedLibrary.Pipelines.Validations;

/// <summary>
/// Defines a contract for capturing and storing information related to validation
/// failures, including command metadata, status details, and a collection of
/// validation error information.
/// </summary>
[SuppressMessage("Usage", "CA2227:Collection properties should be read only")]
public interface IValidationFailures
{
    /// <summary>
    /// Gets or sets the name or identification of the command associated with validation failures.
    /// This property provides metadata about the command, which can be helpful for identifying
    /// the operation that caused the validation issues.
    /// </summary>
    string Command { get; set; }

    /// <summary>
    /// Gets or sets a dictionary containing key-value pairs that provide
    /// additional contextual information or metadata related to the command.
    /// This property is useful for storing and accessing supplemental data
    /// that might assist in understanding or resolving validation failures.
    /// </summary>
    Dictionary<string, string> CommandValues { get; set; }

    /// <summary>
    /// Gets or sets the source or context from which the validation errors originated.
    /// This property provides information that can help identify the origin of the request
    /// or operation associated with validation failures.
    /// </summary>
    string Origin { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code associated with the validation failures.
    /// This property indicates the HTTP response status that should be returned
    /// as a result of the validation errors encountered during the request processing.
    /// </summary>
    int HttpStatusCode { get; set; }

    /// <summary>
    /// Gets or sets a descriptive message that provides information about the
    /// validation failures encountered. This property can be used to clarify
    /// the context or details of the errors for easier understanding.
    /// </summary>
    string Message { get; set; }

    /// <summary>
    /// Gets or sets the collection of validation failures that occurred during the
    /// execution of a command. This property provides detailed information about
    /// each validation error, which can help diagnose and address issues within the
    /// command-handling pipeline.
    /// </summary>
    public List<FluentValidation.Results.ValidationFailure>  Failures { get; set; }
}
