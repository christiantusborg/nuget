using System.Diagnostics.CodeAnalysis;

namespace QuVian.SharedLibrary.MultiTenancy;

/// <summary>
///     Represents the configuration section for tenants.
/// </summary>
public class TenantConfigurationSection
{
    /// <summary>
    ///     Gets or sets the list of tenants.
    /// </summary>
    /// <value>
    ///     The list of tenants.
    /// </value>
    [SuppressMessage("Design", "CA1002:Do not expose generic lists")]
    [SuppressMessage("Usage", "CA2227:Collection properties should be read only")]
    public List<Tenant> Tenants { get; set; } = new();
}
