using QuVian.SharedLibrary.MultiTenancy.Interfaces;

namespace QuVian.SharedLibrary.MultiTenancy;

/// <summary>
///     The result of the session cache connection strings.
/// </summary>
// ReSharper disable once ClassNeverInstantiated.Global
public sealed class SessionCacheConnectionStringsResult : ISessionCacheConnectionStringsResult
{
    /// <inheritdoc cref="SessionCacheConnectionStringsResult" />
    public required string ConnectionStringType { get; set; }

    /// <inheritdoc cref="SessionCacheConnectionStringsResult" />
    public required string ConnectionString { get; set; }
}
