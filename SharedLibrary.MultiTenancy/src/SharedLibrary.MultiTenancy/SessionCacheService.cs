using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using QuVian.SharedLibrary.Extensions.Strings.Cryptography.HybridCryptography;
using QuVian.SharedLibrary.MultiTenancy.Domain;
using QuVian.SharedLibrary.MultiTenancy.Interfaces;
using QuVian.SharedLibrary.Repositories.Interfaces;
using QuVian.SharedLibrary.Repositories.Specifications;

namespace QuVian.SharedLibrary.MultiTenancy;

public class SessionCacheService(
    IDistributedCache cacheService,
    IHybridStringCryptography hybridStringCryptography,
    IApplicationSessionRepository applicationSessionRepository,
    IOrganizationConnectionStringRepository organizationConnectionStringRepository)
    : ISessionCacheService
{
    public async Task<ISessionCacheResult?> GetSessionAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        //TODO implement assistance to get the more logs!
        var sessionEncrypted = await cacheService.GetStringAsync(sessionId + "_Session", cancellationToken).ConfigureAwait(false);

        if (sessionEncrypted is not null)
        {
            var sessionDeEncrypted =
                await hybridStringCryptography.HybridDecryptAsync(sessionEncrypted, typeof(SessionCacheResult)).ConfigureAwait(false);

            var session = JsonSerializer.Deserialize<SessionCacheResult>(sessionDeEncrypted);

            if (session is not null)
            {
                return session;
            }
        }

        var specificationSession = new Specification<ApplicationSession>();
        specificationSession.AddWhere(x => x.SessionId == sessionId);
        var sessionDatabase = await applicationSessionRepository.GetAsync(specificationSession, cancellationToken).ConfigureAwait(false);

        if (sessionDatabase is null)
        {
            return null;
        }

        var specificationOrganization = new Specification<OrganizationConnectionString>();
        specificationOrganization.AddWhere(x => x.OrganizationId == sessionDatabase.OrganizationId);

        var databaseConnectionStrings =
            await organizationConnectionStringRepository.GetAsync(specificationOrganization, cancellationToken).ConfigureAwait(false);

        if (databaseConnectionStrings is null)
        {
            return null;
        }

        var decryptedConnectionString = await hybridStringCryptography.HybridDecryptAsync(databaseConnectionStrings.ConnectionStringEncrypted, typeof(SessionCacheService)).ConfigureAwait(false);

        var sessionDatabaseResponse = new SessionCacheResult
        {
            OrganizationId = sessionDatabase.OrganizationId,
            SessionId = sessionDatabase.SessionId,
            UserId = sessionDatabase.UserId,
            IpAddressEncrypted = sessionDatabase.IpAddressEncrypted,
            RefreshTokenHashed = sessionDatabase.RefreshTokenHashed,
            UserAgentEncrypted = sessionDatabase.UserAgentEncrypted,
            ActionAt = sessionDatabase.ActionAt,
            CreatedAt = sessionDatabase.CreatedAt,
            ModifiedAt = sessionDatabase.ModifiedAt,
            RefreshTokenExpiresAt = sessionDatabase.RefreshTokenExpiresAt,
            ConnectionString = decryptedConnectionString,
        };

        var sessionDatabaseSerialized = JsonSerializer.Serialize(sessionDatabaseResponse);
        var sessionDatabaseEncrypted = await hybridStringCryptography.HybridEncryptAsync(sessionDatabaseSerialized, typeof(SessionCacheResult));

        var options = new DistributedCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(15));

        await cacheService.SetStringAsync(sessionId + "_Session",
            sessionDatabaseEncrypted,
            options,
            cancellationToken).ConfigureAwait(false);

        return sessionDatabaseResponse;
    }
}
