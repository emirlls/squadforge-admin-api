using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.Board;

public class BoardPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            BoardPermissions.GroupName,
            BoardPermissions.Default,
            BoardPermissions.Apply,
            BoardPermissions.Manage
        );
    }
}
