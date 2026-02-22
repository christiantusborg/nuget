using QuVian.SharedLibrary.MultiTenancy.Interfaces;

namespace QuVian.SharedLibrary.MultiTenancy;

/// <summary>
///     Represents a service for managing the current tenant.
/// </summary>
public class TenantService : ITenantGetter, ITenantSetter
{
    /// <summary>
    ///     Gets or sets the tenant associated with the property.
    /// </summary>
    /// <value>
    ///     The tenant associated with the property.
    /// </value>
    public Tenant Tenant { get; private set; } = default!;

    /// <summary>
    ///     Sets the tenant for the current session.
    /// </summary>
    /// <param name="tenant">The tenant object to set.</param>
    public void SetTenant(Tenant tenant)
    {
        Tenant = tenant;
    }
}
