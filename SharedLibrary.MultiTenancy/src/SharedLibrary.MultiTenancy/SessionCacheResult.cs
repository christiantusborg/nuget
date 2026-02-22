using QuVian.SharedLibrary.MultiTenancy.Interfaces;

namespace QuVian.SharedLibrary.MultiTenancy;

/// <summary>
///     The result of the session cache.
/// </summary>
public sealed class SessionCacheResult : ISessionCacheResult
{
    /// <inheritdoc cref="SessionCacheResult" />
    public required Guid SessionId { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public required Guid UserId { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public required Guid OrganizationId { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public required string RefreshTokenHashed { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public DateTime RefreshTokenExpiresAt { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public required string IpAddressEncrypted { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public required string UserAgentEncrypted { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public DateTime ActionAt { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public DateTime CreatedAt { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public DateTime ModifiedAt { get; set; }

    /// <inheritdoc cref="SessionCacheResult" />
    public required string ConnectionString { get; set; }
}
