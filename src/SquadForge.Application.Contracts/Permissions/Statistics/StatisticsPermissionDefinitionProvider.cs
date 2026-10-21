using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.Statistics;

public class StatisticsPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(context, StatisticsPermissions.GroupName, StatisticsPermissions.Default);
    }
}
