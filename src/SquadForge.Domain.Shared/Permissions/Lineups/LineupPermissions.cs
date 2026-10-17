using SquadForge.Constants;

namespace SquadForge.Permissions.Lineups;

public static class LineupPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.Lineups";

    public const string Default = $"{GroupName}.{PermissionTypes.Default}";
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";
    public const string Update = $"{GroupName}.{PermissionTypes.Update}";
    public const string Delete = $"{GroupName}.{PermissionTypes.Delete}";

    /// <summary>Get a lineup suggested from the voted skill ratings.</summary>
    public const string Suggest = $"{GroupName}.{PermissionTypes.Suggest}";
}
