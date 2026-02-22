namespace QuVian.SharedLibrary.MultiTenancy.Interfaces;

/// <summary>
/// Represents the result of a session cache operation, encapsulating
/// session-specific details such as identifiers, tokens, timestamps,
/// and connection information.
/// </summary>
public interface ISessionCacheResult
{
    /// <inheritdoc cref="ISessionCacheResult" />
    public Guid SessionId { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public Guid UserId { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public Guid OrganizationId { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public string RefreshTokenHashed { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public DateTime RefreshTokenExpiresAt { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public string IpAddressEncrypted { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public string UserAgentEncrypted { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public DateTime ActionAt { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public DateTime CreatedAt { get; set; }

    /// <inheritdoc cref="ISessionCacheResult" />
    public DateTime ModifiedAt { get; set; }

    /// <summary>
    ///     Gets or sets the connection string used for connecting to a database.
    /// </summary>
    /// <value>
    ///     The connection string used for connecting to a database.
    /// </value>
    public string ConnectionString { get; set; }

}
