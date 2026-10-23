using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Shouldly;
using SquadForge.Permissions;
using SquadForge.Permissions.FeatureSettings;
using SquadForge.Permissions.ProfilePhotos;
using SquadForge.Permissions.Teams;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Xunit;

namespace SquadForge.Permissions;

public class PermissionTests : SquadForgeApplicationTestBase
{
    public static TheoryData<Type> EndpointTypes()
    {
        var data = new TheoryData<Type>();
        var endpointTypes = typeof(SquadForgeAppService).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(SquadForgeAppService)))
            .Concat(typeof(SquadForgeController).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(SquadForgeController))))
            .Where(t => !t.IsAbstract)
            .OrderBy(t => t.FullName);

        foreach (var type in endpointTypes)
        {
            data.Add(type);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(EndpointTypes))]
    public void Every_endpoint_requires_a_defined_permission_unless_it_is_explicitly_anonymous(Type endpointType)
    {
        var definedPermissions = SquadForgePermissions.GetAll().ToHashSet();
        var isAnonymousType = endpointType.GetCustomAttribute<AllowAnonymousAttribute>() is not null;

        var endpoints = endpointType
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => !m.IsSpecialName && m.GetCustomAttribute<AllowAnonymousAttribute>() is null)
            .ToList();

        if (isAnonymousType)
        {
            endpoints.ShouldAllBe(m => !m.GetCustomAttributes<AuthorizeAttribute>().Any());
            return;
        }

        foreach (var endpoint in endpoints)
        {
            var policies = endpoint.GetCustomAttributes<AuthorizeAttribute>().Select(a => a.Policy).ToList();

            policies.ShouldNotBeEmpty($"{endpointType.Name}.{endpoint.Name} has no permission.");
            policies.ShouldAllBe(policy => policy != null && definedPermissions.Contains(policy),
                $"{endpointType.Name}.{endpoint.Name} uses an undefined permission.");
        }
    }

    [Fact]
    public async Task Every_permission_is_defined_and_localized_in_both_languages()
    {
        var definitionManager = GetRequiredService<IPermissionDefinitionManager>();
        var localizerFactory = GetRequiredService<IStringLocalizerFactory>();

        var defined = (await definitionManager.GetPermissionsAsync())
            .Where(p => p.Name.StartsWith(SquadForgePermissions.Prefix + "."))
            .ToList();

        defined.Select(p => p.Name).ShouldBe(SquadForgePermissions.GetAll(), ignoreOrder: true);

        foreach (var culture in new[] { "en", "tr" })
        {
            using (CultureHelper.Use(culture))
            {
                foreach (var permission in defined)
                {
                    permission.DisplayName.Localize(localizerFactory).ResourceNotFound
                        .ShouldBeFalse($"{permission.Name} has no '{culture}' text.");
                }
            }
        }
    }

    [Fact]
    public void Players_get_every_permission_except_administration()
    {
        string[] administration = [TeamPermissions.ViewAll, FeatureSettingPermissions.Default, FeatureSettingPermissions.Update];

        var playerPermissions = SquadForgePermissions.GetPlayerPermissions();

        playerPermissions.ShouldNotContain(p => administration.Contains(p));
        playerPermissions.ShouldContain(TeamPermissions.Create);
        playerPermissions.ShouldContain(ProfilePhotoPermissions.Update);
        playerPermissions.Count.ShouldBe(SquadForgePermissions.GetAll().Count - administration.Length);
    }
}
