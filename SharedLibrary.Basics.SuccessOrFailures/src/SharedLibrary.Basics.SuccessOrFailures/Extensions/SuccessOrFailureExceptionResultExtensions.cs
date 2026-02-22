using System.Text.Json;
using Microsoft.AspNetCore.Http;
using QuVian.SharedLibrary.Basics.SuccessOrFailures.Exceptions;
using QuVian.SharedLibrary.Basics.SuccessOrFailures.Helpers;
using QuVian.SharedLibrary.Interfaces.Mappers;

namespace QuVian.SharedLibrary.Basics.SuccessOrFailures.Extensions;

/// <summary>
/// Provides extension methods for handling <see cref="SuccessOrFailureException" /> instances
/// to create and manage <see cref="IResult" /> objects, with optional mapping support.
/// </summary>
public static class SuccessOrFailureExceptionResultExtensions
{
    private static readonly JsonSerializerOptions s_defaultJsonOptions = new();

    /// <summary>
    /// Converts the specified <see cref="SuccessOrFailureException" /> instance to an <see cref="IResult" /> object.
    /// </summary>
    /// <param name="successOrFailureException">
    /// The <see cref="SuccessOrFailureException" /> instance to convert.
    /// </param>
    /// <returns>
    /// An <see cref="IResult" /> object representing the data derived from the <paramref name="successOrFailureException" />.
    /// </returns>
    public static IResult ToResult(this SuccessOrFailureException successOrFailureException) => successOrFailureException.ToResultMapped();

    /// <summary>
    /// Converts the specified <see cref="SuccessOrFailureException" /> instance to an <see cref="IResult" /> object,
    /// optionally using a provided mapper to customize the conversion.
    /// </summary>
    /// <param name="successOrFailureException">
    /// The <see cref="SuccessOrFailureException" /> instance to convert.
    /// </param>
    /// <param name="successOrFailureExceptionMapper">
    /// An optional mapper to transform the <see cref="SuccessOrFailureException" /> into an <see cref="IResult" /> object.
    /// If no mapper is provided, a default conversion will be performed.
    /// </param>
    /// <returns>
    /// An <see cref="IResult" /> object representing the converted data or default formatted result
    /// based on the input <paramref name="successOrFailureException" />.
    /// </returns>
    public static IResult ToResultMapped(this SuccessOrFailureException successOrFailureException,
        IMapper<SuccessOrFailureException, IResult>? successOrFailureExceptionMapper = null)
    {
        ArgumentNullException.ThrowIfNull(successOrFailureException);

        var httpStatusCode = GetHttpStatusCode(successOrFailureException);
        var exceptionResult = GetExceptionResult(successOrFailureException);

        if (successOrFailureExceptionMapper != null)
        {
            return successOrFailureExceptionMapper.MapFrom(successOrFailureException);
        }

        return Results.Json(exceptionResult, s_defaultJsonOptions, null, httpStatusCode);
    }

    /// <summary>
    /// Gets the HTTP status code associated with the specified <see cref="SuccessOrFailureException" /> instance.
    /// </summary>
    private static int GetHttpStatusCode(SuccessOrFailureException exception)
    {
        return exception.HttpStatusCode;
    }

    /// <summary>
    /// Retrieves the result associated with the provided <see cref="SuccessOrFailureException" /> instance.
    /// When the result is a <see cref="SuccessOrFailureAssistantMessage"/>, returns a safe DTO
    /// that excludes <c>CommandValues</c> to prevent leaking internal data.
    /// </summary>
    private static object GetExceptionResult(SuccessOrFailureException exception)
    {
        if (exception.Result is SuccessOrFailureAssistantMessage assistantMessage)
        {
            return new SuccessOrFailureHttpSafeResponse
            {
                Message = assistantMessage.Message,
                HttpStatusCode = assistantMessage.HttpStatusCode,
            };
        }

        return exception.Result ?? new SuccessOrFailureNothing();
    }
}
