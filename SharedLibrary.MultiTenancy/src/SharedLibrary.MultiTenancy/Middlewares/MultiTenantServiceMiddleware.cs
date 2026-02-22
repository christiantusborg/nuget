using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using QuVian.SharedLibrary.Extensions.ClaimsPrincipalExtensions;
using QuVian.SharedLibrary.MultiTenancy.Interfaces;

namespace QuVian.SharedLibrary.MultiTenancy.Middlewares;

/// <summary>
///     Middleware for multi-tenant service handling.
/// </summary>
public class MultiTenantServiceMiddleware : IMiddleware
{
    private readonly ILogger<MultiTenantServiceMiddleware> _logger;
    private readonly ISessionCacheService _sessionCacheService;
    private readonly ITenantSetter _setter;

    /// <summary>
    ///     Initializes a new instance of the MultiTenantServiceMiddleware class.
    /// </summary>
    /// <param name="setter">The ITenantSetter implementation that sets the tenant for the current request.</param>
    /// <param name="sessionCacheService">The ISessionCacheService implementation used for caching session data.</param>
    /// <param name="logger">The ILogger implementation used for logging.</param>
    public MultiTenantServiceMiddleware(
        ITenantSetter setter,
        ISessionCacheService sessionCacheService,
        ILogger<MultiTenantServiceMiddleware> logger)
    {
        _setter = setter;
        _sessionCacheService = sessionCacheService;
        _logger = logger;
    }

    /// <summary>
    ///     Invokes the given <see cref="RequestDelegate" /> asynchronously.
    /// </summary>
    /// <param name="context">The <see cref="HttpContext" /> object representing the current HTTP request.</param>
    /// <param name="next">The next middleware delegate in the request pipeline.</param>
    /// <returns>A <see cref="Task" /> representing the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        Debug.Assert(context != null, nameof(context) + " != null");
        Debug.Assert(next != null, nameof(next) + " != null");
        var userSession = context.User.GetSessionId();

        if (userSession == Guid.Empty)
        {

            await next(context).ConfigureAwait(false);
            return;
        }

        var currentUserSession = await _sessionCacheService.GetSessionAsync(userSession, CancellationToken.None).ConfigureAwait(false);

        if (currentUserSession is null)
        {
            context.Response.StatusCode = StatusCodes.Status412PreconditionFailed;
            return;
        }

        var appConnectionString = currentUserSession.ConnectionString;

        if (appConnectionString == null)
        {
            context.Response.StatusCode = StatusCodes.Status412PreconditionFailed;
            return;
        }

        var organizationId = currentUserSession.OrganizationId;

        var tenant = new Tenant
        {
            Id = organizationId, Name = "", ConnectionString = appConnectionString
        };

#pragma warning disable CA1848
        _logger.LogInformation("Organization ID {Id}", tenant.Id);
#pragma warning restore CA1848
        _setter.SetTenant(tenant);

        await next(context).ConfigureAwait(false);
    }
}
