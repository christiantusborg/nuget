using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Http;
using QuVian.SharedLibrary.Basics.SuccessOrFailures.Exceptions;

namespace QuVian.SharedLibrary.Basics.SuccessOrFailures.Helpers;

/// <summary>
/// Provides helper methods for creating <see cref="SuccessOrFailure{T}" /> instances with pre-defined error messages
/// and HTTP status codes for various scenarios involving entities.
/// </summary>
/// <typeparam name="T">The type of the success value in the <see cref="SuccessOrFailure{T}" /> instance.</typeparam>
public static class SuccessOrFailureHelper<T>
{
    /// <summary>
    /// Creates an <see cref="entity" /> instance representing an entity not found error with a pre-defined error
    /// message and HTTP status code.
    /// </summary>
    /// <param name="entity">The type of the entity that was not found.</param>
    /// <returns>An <see cref="SuccessOrFailure{TSuccess}" /> instance representing an entity not found error.</returns>
    public static SuccessOrFailure<T> EntityNotFound(Type entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return Create($"Entity_{entity.Name}_NotFound", StatusCodes.Status404NotFound);
    }

    /// <summary>
    /// Creates an <see cref="entity" /> instance representing an entity already exists error with a pre-defined error
    /// message and HTTP status code.
    /// </summary>
    /// <param name="entity">The type of the entity that already exists.</param>
    /// <returns>An <see cref="SuccessOrFailure{TSuccess}" /> instance representing an entity already exists error.</returns>
    public static SuccessOrFailure<T> EntityAlreadyExists(Type entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return Create($"Entity_{entity.Name}_AlreadyExists", StatusCodes.Status409Conflict);
    }

    /// <summary>
    /// Creates an <see cref="entity" /> instance representing an administrator role required error with a pre-defined
    /// error message and HTTP status code.
    /// </summary>
    /// <param name="entity">The type of the entity for which the administrator role is required.</param>
    /// <returns>An <see cref="SuccessOrFailure{TSuccess}" /> instance representing an administrator role required error.</returns>
    public static SuccessOrFailure<T> AdministratorRoleRequired(Type entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return Create($"AdministratorRoleRequired_{entity.Name}", StatusCodes.Status401Unauthorized);
    }

    /// <summary>
    /// Creates an <see cref="entity" /> instance representing a bad permissions error with a pre-defined error message
    /// and HTTP status code.
    /// </summary>
    /// <param name="entity">The type of the entity for which the permissions are insufficient or invalid.</param>
    /// <returns>An <see cref="SuccessOrFailure{TSuccess}" /> instance representing a bad permissions error.</returns>
    public static SuccessOrFailure<T> BadPermissions(Type entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return Create($"BadPermissions_{entity.Name}", StatusCodes.Status403Forbidden);
    }

    /// <summary>
    /// Creates an instance of <see cref="SuccessOrFailure{TSuccess}" /> representing an error with the provided error message and HTTP status code.
    /// </summary>
    /// <param name="message">The error message describing the issue.</param>
    /// <param name="statusCodes">The HTTP status code associated with the error. Defaults to <see cref="StatusCodes.Status400BadRequest" />.</param>
    /// <param name="callerMember">The name of the calling member, supplied automatically by the compiler.</param>
    /// <returns>An instance of <see cref="SuccessOrFailure{TSuccess}" /> encapsulating the specified error and status code.</returns>
    public static SuccessOrFailure<T> Create(string message, int statusCodes = StatusCodes.Status400BadRequest,
        [CallerMemberName] string callerMember = "")
    {
        var successOrFailureError = new SuccessOrFailureException(message, callerMember, statusCodes);
        return new SuccessOrFailure<T>(successOrFailureError);
    }
}
