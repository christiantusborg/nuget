namespace QuVian.SharedLibrary.MultiTenancy.Interfaces;

/// <summary>
/// Represents the result for retrieving session cache connection strings.
/// </summary>
public interface ISessionCacheConnectionStringsResult
{
    /// <summary>
    /// Specifies the type or category of the connection string used.
    /// </summary>
    public string ConnectionStringType { get; set; }

    /// <summary>
    /// Represents the specific connection string used for accessing a session cache.
    /// </summary>
    public string ConnectionString { get; set; }
}