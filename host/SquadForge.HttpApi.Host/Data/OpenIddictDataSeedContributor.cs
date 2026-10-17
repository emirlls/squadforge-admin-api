using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using OpenIddict.Abstractions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Uow;

namespace SquadForge.Data;

/// <summary>
/// Registers the API scope and the public clients that log users in with the password grant:
/// the mobile/web app and Swagger UI.
/// </summary>
public class OpenIddictDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IOpenIddictApplicationManager _applicationManager;
    private readonly IOpenIddictScopeManager _scopeManager;
    private readonly IConfiguration _configuration;

    public OpenIddictDataSeedContributor(
        IOpenIddictApplicationManager applicationManager,
        IOpenIddictScopeManager scopeManager,
        IConfiguration configuration
    )
    {
        _applicationManager = applicationManager;
        _scopeManager = scopeManager;
        _configuration = configuration;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        await CreateApiScopeAsync();
        await CreatePasswordClientAsync(_configuration[AuthConstants.AppClientIdKey] ?? AuthConstants.DefaultAppClientId, "SquadForge App");
        await CreatePasswordClientAsync(_configuration[AuthConstants.SwaggerClientIdKey] ?? AuthConstants.DefaultSwaggerClientId, "Swagger UI");
    }

    private async Task CreateApiScopeAsync()
    {
        if (await _scopeManager.FindByNameAsync(AuthConstants.Scope) is not null)
        {
            return;
        }

        await _scopeManager.CreateAsync(new OpenIddictScopeDescriptor
        {
            Name = AuthConstants.Scope,
            DisplayName = "SquadForge API",
            Resources = { AuthConstants.Audience }
        });
    }

    private async Task CreatePasswordClientAsync(string clientId, string displayName)
    {
        if (await _applicationManager.FindByClientIdAsync(clientId) is not null)
        {
            return;
        }

        await _applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            DisplayName = displayName,
            ClientType = OpenIddictConstants.ClientTypes.Public,
            ConsentType = OpenIddictConstants.ConsentTypes.Implicit,
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.Endpoints.Revocation,
                OpenIddictConstants.Permissions.GrantTypes.Password,
                OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                OpenIddictConstants.Permissions.Scopes.Email,
                OpenIddictConstants.Permissions.Scopes.Profile,
                OpenIddictConstants.Permissions.Scopes.Roles,
                OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.OfflineAccess,
                OpenIddictConstants.Permissions.Prefixes.Scope + AuthConstants.Scope
            }
        });
    }
}
