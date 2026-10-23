using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.FeatureSettings;

public class FeatureSettingPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            FeatureSettingPermissions.GroupName,
            FeatureSettingPermissions.Default,
            FeatureSettingPermissions.Update
        );
    }
}
