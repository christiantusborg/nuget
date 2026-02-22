namespace QuVian.SharedLibrary.MultiTenancy.Interfaces;

/// <summary>
/// Represents an interface for setting the tenant key.
/// </summary>
public interface ITenantSetter
{
    /// <summary>
    ///     Sets the tenant for the application.
    /// </summary>
    /// <param name="key">
    ///     The tenant key to set.
    /// </param>
    /// <remarks>
    ///     This method sets the tenant for the application. The tenant key
    ///     represents the current tenant being used by the application.
    /// </remarks>
    void SetTenant(Tenant key);
}
