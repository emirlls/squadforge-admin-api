using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SquadForge.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Uow;
using IdentityRole = Volo.Abp.Identity.IdentityRole;

namespace SquadForge.Data;

/// <summary>
/// Creates the default <c>player</c> role (assigned to everyone who registers) and grants it every
/// SquadForge permission a player needs. Administration permissions stay with the <c>admin</c> role,
/// which ABP grants all permissions. Re-running is safe: missing grants are added, nothing is removed.
/// </summary>
public class PlayerRoleDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly IdentityRoleManager _roleManager;
    private readonly ILookupNormalizer _lookupNormalizer;
    private readonly IPermissionDataSeeder _permissionDataSeeder;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;

    public PlayerRoleDataSeedContributor(
        IIdentityRoleRepository roleRepository,
        IdentityRoleManager roleManager,
        ILookupNormalizer lookupNormalizer,
        IPermissionDataSeeder permissionDataSeeder,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant
    )
    {
        _roleRepository = roleRepository;
        _roleManager = roleManager;
        _lookupNormalizer = lookupNormalizer;
        _permissionDataSeeder = permissionDataSeeder;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        using (_currentTenant.Change(context.TenantId))
        {
            await EnsureRoleExistsAsync(context);

            await _permissionDataSeeder.SeedAsync(
                RolePermissionValueProvider.ProviderName,
                AuthConstants.PlayerRoleName,
                SquadForgePermissions.GetPlayerPermissions(),
                context.TenantId
            );
        }
    }

    private async Task EnsureRoleExistsAsync(DataSeedContext context)
    {
        var normalizedName = _lookupNormalizer.NormalizeName(AuthConstants.PlayerRoleName);
        if (await _roleRepository.FindByNormalizedNameAsync(normalizedName) is not null)
        {
            return;
        }

        var role = new IdentityRole(_guidGenerator.Create(), AuthConstants.PlayerRoleName, context.TenantId)
        {
            IsDefault = true,
            IsPublic = true
        };

        (await _roleManager.CreateAsync(role)).CheckErrors();
    }
}
