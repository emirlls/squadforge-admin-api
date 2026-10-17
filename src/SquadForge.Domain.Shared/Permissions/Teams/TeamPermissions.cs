using SquadForge.Constants;

namespace SquadForge.Permissions.Teams;

public static class TeamPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.Teams";

    /// <summary>View own teams and squads, leave a team.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";

    /// <summary>Edit the team profile and logo, edit player cards.</summary>
    public const string Update = $"{GroupName}.{PermissionTypes.Update}";
    public const string Delete = $"{GroupName}.{PermissionTypes.Delete}";

    /// <summary>Release players and hand over the head coach role.</summary>
    public const string ManageMembers = $"{GroupName}.{PermissionTypes.ManageMembers}";

    /// <summary>Platform administration: list every team.</summary>
    public const string ViewAll = $"{GroupName}.{PermissionTypes.ViewAll}";
}
