using SquadForge.Constants;

namespace SquadForge.Permissions.Board;

public static class BoardPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.Board";

    /// <summary>See the open board of the user's city, set the city and follow own applications.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Apply to open listings.</summary>
    public const string Apply = $"{GroupName}.{PermissionTypes.Apply}";

    /// <summary>Publish and close the team's listings and decide on applications. Head coach only.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
