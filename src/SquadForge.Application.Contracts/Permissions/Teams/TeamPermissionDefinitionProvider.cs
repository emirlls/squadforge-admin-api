using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.Teams;

public class TeamPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            TeamPermissions.GroupName,
            TeamPermissions.Default,
            TeamPermissions.Create,
            TeamPermissions.Update,
            TeamPermissions.Delete,
            TeamPermissions.ManageMembers,
            TeamPermissions.ViewAll
        );
    }
}
