using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.Matches;

public class MatchPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            MatchPermissions.GroupName,
            MatchPermissions.Default,
            MatchPermissions.Create,
            MatchPermissions.Accept,
            MatchPermissions.Update,
            MatchPermissions.Result,
            MatchPermissions.Cancel
        );
    }
}
