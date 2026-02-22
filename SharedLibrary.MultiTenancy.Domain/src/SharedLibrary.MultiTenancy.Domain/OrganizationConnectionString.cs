using QuVian.SharedLibrary.Repositories.Interfaces;

namespace QuVian.SharedLibrary.MultiTenancy.Domain;

/// <summary>
/// Provides information related to an organization's data connection, including its
/// unique identifier and the encrypted form of its connection string.
/// </summary>
public class OrganizationConnectionString : IEntity
{
    /// <inheritdoc cref="OrganizationConnectionString" />
    public required Guid OrganizationId { get; set; }

    /// <inheritdoc cref="OrganizationConnectionString" />
    public required string ConnectionStringEncrypted { get; set; }
}