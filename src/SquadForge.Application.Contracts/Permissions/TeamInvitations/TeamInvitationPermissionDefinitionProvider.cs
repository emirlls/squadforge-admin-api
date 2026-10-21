using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.TeamInvitations;

public class TeamInvitationPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            TeamInvitationPermissions.GroupName,
            TeamInvitationPermissions.Default,
            TeamInvitationPermissions.Create,
            TeamInvitationPermissions.Delete,
            TeamInvitationPermissions.Accept
        );
    }
}
