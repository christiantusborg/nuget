using FluentValidation;
using MediatR;
using QuVian.SharedLibrary.Basics.EitherBasics.Exceptions;

namespace QuVian.SharedLibrary.Pipelines.Validations;

/// <summary>
/// Represents a behavior pipeline for handling validations in a MediatR request pipeline.
/// </summary>
/// <typeparam name="TRequest">The type of the request being processed.</typeparam>
/// <typeparam name="TResponse">The type of the response returned by the handler.</typeparam>
/// <remarks>
/// This pipeline behavior is responsible for performing validation on a given request using the provided validators.
/// If any validation errors are detected, it encapsulates the errors in an <see cref="EitherException"/>
/// and creates a response that contains those errors. If no validators are present
/// or no validation errors are detected, the behavior proceeds to the next step in the pipeline.
/// </remarks>
public class ValidationPipelineBehaviour<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    /// <summary>
    /// Handles the pipeline behavior for validating a request before it reaches its handler. If validation fails,
    /// an EitherException is created and encapsulated in the response.
    /// </summary>
    /// <typeparam name="TRequest">The type of the request object being validated.</typeparam>
    /// <typeparam name="TResponse">The type of the response expected from the handler.</typeparam>
    /// <param name="request">The incoming request to be processed.</param>
    /// <param name="next">The next delegate in the MediatR pipeline, representing the handler.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task that represents the asynchronous execution of the pipeline behavior.
    /// It returns the response if validation is successful, or a response encapsulating an EitherException
    /// if validation fails.
    /// </returns>
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next().ConfigureAwait(false);
        }

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken))
        ).ConfigureAwait(false);

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure != null)
            .ToList();

        if (failures.Count == 0)
        {
            return await next().ConfigureAwait(false);
        }

        var validationFailures = new Dictionary<string, object>
        {
            { "ValidationFailures", failures }
        };

        var eitherException = new EitherException(validationFailures, "ValidationPipelineBehaviour_ValidationFailures");

        var responseType = typeof(TResponse);
        var response = (TResponse)Activator.CreateInstance(responseType, eitherException)!;
        return response;
    }
}