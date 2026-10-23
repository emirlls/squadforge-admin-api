using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.AttendancePolls;

public class AttendancePollPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            AttendancePollPermissions.GroupName,
            AttendancePollPermissions.Default,
            AttendancePollPermissions.Create,
            AttendancePollPermissions.Respond,
            AttendancePollPermissions.Manage
        );
    }
}
