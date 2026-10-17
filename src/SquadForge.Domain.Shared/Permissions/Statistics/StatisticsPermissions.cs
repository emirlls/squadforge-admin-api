using SquadForge.Constants;

namespace SquadForge.Permissions.Statistics;

public static class StatisticsPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.Statistics";

    public const string Default = $"{GroupName}.{PermissionTypes.Default}";
}
