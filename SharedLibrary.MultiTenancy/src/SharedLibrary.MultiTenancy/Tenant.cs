namespace QuVian.SharedLibrary.MultiTenancy;

/// <summary>
///     Represents a tenant.
/// </summary>
public class Tenant
{
    /// <summary>
    ///     Gets or sets the unique identifier for the property.
    /// </summary>
    public Guid Id { get; set; } = Guid.Empty;

    /// <summary>
    ///     Gets or sets the name of the property.
    /// </summary>
    /// <value>
    ///     The name of the property.
    /// </value>
    public string Name { get; set; } = "";

    /// <summary>
    ///     Gets or sets the connection string used to connect to the database.
    /// </summary>
    /// <value>
    ///     The connection string.
    /// </value>
    public string ConnectionString { get; set; } = "";
}
