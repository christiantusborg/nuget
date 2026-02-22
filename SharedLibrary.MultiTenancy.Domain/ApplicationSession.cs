using QuVian.SharedLibrary.Repositories.Interfaces;

namespace QuVian.SharedLibrary.MultiTenancy.Domain;

/// <summary>
/// Represents a session for an application user within a multi-tenant environment.
/// This class maintains information related to the session, including user identification,
/// organization linkage, and security details such as refresh tokens and IP address information.
/// </summary>
public class ApplicationSession : IEntity
{
    /// <inheritdoc cref="ApplicationSession" />
    public required Guid SessionId { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required Guid UserId { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required Guid OrganizationId { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required string RefreshTokenHashed { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public DateTime RefreshTokenExpiresAt { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required string IpAddressEncrypted { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required string UserAgentEncrypted { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required Guid IpAddressDeterministic { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public required Guid UserAgentDeterministic { get; set; }


    /// <inheritdoc cref="ApplicationSession" />
    public DateTime ActionAt { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public DateTime CreatedAt { get; set; }

    /// <inheritdoc cref="ApplicationSession" />
    public DateTime ModifiedAt { get; set; }

}