namespace QuVian.SharedLibrary.MultiTenancy.Interfaces;

/// <summary>
/// Provides an interface for managing and retrieving session data from a cache service.
/// </summary>
public interface ISessionCacheService
{
    /// <summary>
    ///     Retrieves the session corresponding to the provided sessionId asynchronously.
    /// </summary>
    /// <param name="sessionId">The unique identifier for the session.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
    /// <returns>
    ///     A task representing the asynchronous operation that returns an <see cref="ISessionCacheResult" /> instance.
    ///     The result can be <see langword="null" /> if no session with the provided sessionId is found.
    /// </returns>
    /// <remarks>
    ///     This method retrieves the session information from the cache based on the provided sessionId.
    ///     It returns the session information wrapped in an <see cref="ISessionCacheResult" /> instance.
    ///     If no session with the provided sessionId is found, the result will be <see langword="null" />.
    /// </remarks>
    public Task<ISessionCacheResult?> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken);
}