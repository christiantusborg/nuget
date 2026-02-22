using MediatR;
using QuVian.SharedLibrary.Basics.EitherBasics;
using QuVian.SharedLibrary.MessageQueues.Interfaces;
using QuVian.SharedLibrary.Validations;

namespace QuVian.SharedLibrary.Interfaces;

public interface IHandleableCommand<TRequest, TValidator, THandler, TResult>
    : IRequest<Either<TResult>>
    where TRequest : IHandleableCommand<TRequest, TValidator, THandler, TResult> // Ensures self-referencing constraint
    where TResult : IMessageQueue // Ensure TResult (inside Either<TResult>) implements IMessageQueue
    where TValidator : BaseValidator<TRequest> // Validator for command
    where THandler : IRequestHandler<TRequest, Either<TResult>>; // Ensure handler returns Either<TResult>