using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using QuVian.SharedLibrary.Basics.SuccessOrFailures.Exceptions;
using QuVian.SharedLibrary.Extensions.TypeExtensions;
using QuVian.SharedLibrary.Interfaces.Mappers;

namespace QuVian.SharedLibrary.Basics.SuccessOrFailures.Extensions;

/// <summary>
/// Provides extension methods for working with <see cref="SuccessOrFailure{TSuccess}"/> instances,
/// allowing their transformation into <see cref="IResult"/> objects.
/// These methods support scenarios such as success or failure handling, resource creation, error mapping,
/// and dependency resolution initialization for streamlined application workflows.
/// </summary>
public static class SuccessOrFailureResultExtensions
{
    /// <summary>
    /// A static field that stores a reference to the service provider used for dependency injection
    /// to resolve services within the extension methods of the current class.
    /// </summary>
    private static volatile IServiceProvider? s_serviceProvider;

    // Initialize the service provider (you may do this in your application startup).
    /// <summary>
    /// Initializes the service provider.
    /// </summary>
    /// <param name="serviceProvider">
    /// The service provider to set, enabling dependency resolution for this extension class.
    /// </param>
    public static void Initialize(IServiceProvider? serviceProvider) => s_serviceProvider = serviceProvider;

    /// <summary>
    /// Converts a SuccessOrFailure object to an IResult object with the Created status code.
    /// </summary>
    /// <typeparam name="TInput">
    /// The type of the success value in the SuccessOrFailure object.
    /// </typeparam>
    /// <typeparam name="TOutput">
    /// The type of the output object.
    /// </typeparam>
    /// <param name="successOrFailure">
    /// The SuccessOrFailure object to be converted.
    /// </param>
    /// <param name="mapper">
    /// The mapper used to map the success value to the output object.
    /// </param>
    /// <param name="successOrFailureExceptionMapper">
    /// An optional mapper that maps exceptions within the SuccessOrFailure object to an IResult.
    /// </param>
    /// <returns>
    /// An IResult object representing the created resource.
    /// </returns>
    public static IResult ToCreatedResult<TInput, TOutput>(this SuccessOrFailure<TInput> successOrFailure,
        IMapper<TInput, TOutput> mapper,
        IMapper<SuccessOrFailureException, IResult>? successOrFailureExceptionMapper = null)
    {
        return ToResult(successOrFailure, mapper, true, successOrFailureExceptionMapper);
    }

    /// <summary>
    /// Converts a <see cref="SuccessOrFailure{TInput}"/> to an <see cref="IResult"/> using the provided mapper and optional configurations.
    /// </summary>
    /// <typeparam name="TInput">
    /// The type of the input data encapsulated by the <see cref="SuccessOrFailure{TInput}"/>.
    /// </typeparam>
    /// <typeparam name="TOutput">
    /// The type of the output data that will be mapped and included in the result.
    /// </typeparam>
    /// <param name="successOrFailure">
    /// The instance of <see cref="SuccessOrFailure{TInput}"/> containing the input data or error.
    /// </param>
    /// <param name="mapper">
    /// The mapper instance used to convert the input data of type <typeparamref name="TInput"/> to the output of type <typeparamref name="TOutput"/>.
    /// </param>
    /// <param name="isCreated">
    /// A boolean flag indicating whether the result is to be treated as a "Created" response. Defaults to false.
    /// </param>
    /// <param name="successOrFailureExceptionMapper">
    /// An optional mapper to convert a <see cref="SuccessOrFailureException"/> to an <see cref="IResult"/> in case of an error.
    /// </param>
    /// <returns>
    /// An instance of <see cref="IResult"/> containing the mapped output or an error response, depending on the <see cref="SuccessOrFailure{TInput}"/> state.
    /// </returns>
    public static IResult ToResult<TInput, TOutput>(this SuccessOrFailure<TInput> successOrFailure,
        IMapper<TInput, TOutput> mapper, bool isCreated = false,
        IMapper<SuccessOrFailureException, IResult>? successOrFailureExceptionMapper = null)
    {
        ArgumentNullException.ThrowIfNull(successOrFailure);
        ArgumentNullException.ThrowIfNull(mapper);

        if (s_serviceProvider is null)
            throw new InvalidOperationException("Service provider has not been initialized. Call Initialize before using this method.");

        var httpContextAccessor = s_serviceProvider.GetService<IHttpContextAccessor>();

        if (httpContextAccessor is null)
            throw new InvalidOperationException("IHttpContextAccessor is not registered in the service provider.");

        if (httpContextAccessor.HttpContext is null)
            throw new InvalidOperationException("HttpContext is not available.");

        if (!successOrFailure.IsSuccess)
        {
            return successOrFailure.GetFaulted().ToResultMapped(successOrFailureExceptionMapper);
        }

        if (successOrFailure.success is null)
        {
            throw new ArgumentNullException(nameof(successOrFailure),
                "QuVian.SharedLibrary.Basics.SuccessOrFailures" + nameof(successOrFailure.success));
        }

        if (isCreated && !OutputTypeInfo<TOutput>.HasProperties)
        {
            return Results.Accepted();
        }
        else if (!isCreated && !OutputTypeInfo<TOutput>.HasProperties)
        {
            var responseObject = Activator.CreateInstance(typeof(TOutput));
            return Results.Ok(responseObject);
        }

        var success = successOrFailure.success!;
        var response = mapper.MapFrom(success);

        if (!isCreated)
            return Results.Ok(response);

        var currentUrl = httpContextAccessor.HttpContext.Request.Path.Value;
        var keyProperty = OutputTypeInfo<TOutput>.KeyProperty;

        if (keyProperty != null)
        {
            var idValue = keyProperty.GetValue(response);
            currentUrl += "/" + idValue;
        }

        return Results.Created(currentUrl, response);
    }

    private static class OutputTypeInfo<TOutput>
    {
        public static readonly bool HasProperties = typeof(TOutput).GetProperties().Length > 0;
        public static readonly PropertyInfo? KeyProperty = typeof(TOutput).GetPropertyWithAttribute<KeyAttribute>();
    }
}
