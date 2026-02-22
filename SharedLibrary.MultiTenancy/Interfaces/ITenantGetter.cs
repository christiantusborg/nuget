namespace QuVian.SharedLibrary.MultiTenancy.Interfaces;

/// <summary>
/// Provides functionality to retrieve tenant information.
/// </summary>
public interface ITenantGetter
{
    /// <summary>
    ///     Gets the Tenant property.
    /// </summary>
    /// <returns>
    ///     The Tenant property.
    /// </returns>
    /// <remarks>
    ///     This property represents the tenant associated with the current object.
    /// </remarks>
    Tenant Tenant { get; }
}
