using SquadForge.Constants;

namespace SquadForge.Permissions.Matches;

public static class MatchPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.Matches";

    /// <summary>View fixtures, match details and challenge links.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Challenge another team and renew the challenge link.</summary>
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";
    public const string Accept = $"{GroupName}.{PermissionTypes.Accept}";

    /// <summary>Set venue, kick-off time and the team sheet.</summary>
    public const string Update = $"{GroupName}.{PermissionTypes.Update}";

    /// <summary>Report and confirm the final score.</summary>
    public const string Result = $"{GroupName}.{PermissionTypes.Result}";
    public const string Cancel = $"{GroupName}.{PermissionTypes.Cancel}";
}
