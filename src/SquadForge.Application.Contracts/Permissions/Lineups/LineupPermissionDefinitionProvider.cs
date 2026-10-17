using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.Lineups;

public class LineupPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            LineupPermissions.GroupName,
            LineupPermissions.Default,
            LineupPermissions.Create,
            LineupPermissions.Update,
            LineupPermissions.Delete,
            LineupPermissions.Suggest
        );
    }
}
