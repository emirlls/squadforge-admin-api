using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.Polls;

public class PollPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            PollPermissions.GroupName,
            PollPermissions.Default,
            PollPermissions.Create,
            PollPermissions.Vote,
            PollPermissions.Manage
        );
    }
}
