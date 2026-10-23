using SquadForge.Constants;

namespace SquadForge.Permissions.AttendancePolls;

public static class AttendancePollPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.AttendancePolls";

    /// <summary>View attendance polls and who answered what.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Ask the squad who is coming.</summary>
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";

    public const string Respond = $"{GroupName}.{PermissionTypes.Respond}";

    /// <summary>Invite more members or cancel the poll.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
