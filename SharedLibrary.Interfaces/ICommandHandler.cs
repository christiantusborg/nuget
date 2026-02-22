using MediatR;
using QuVian.SharedLibrary.Basics.EitherBasics;
using QuVian.SharedLibrary.Repositories.Interfaces;

namespace QuVian.SharedLibrary.Interfaces;

public interface ICommandHandler<TCommand, TResult, TEntity, TRepository>
    : IRequestHandler<TCommand, Either<TResult>>
    where TCommand : IRequest<Either<TResult>>
    where TEntity : Entity
    where TRepository : IRootRepository<TEntity>;