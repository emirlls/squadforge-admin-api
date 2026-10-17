using SquadForge.Constants;

namespace SquadForge.Permissions.TeamInvitations;

public static class TeamInvitationPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.TeamInvitations";

    public const string Default = $"{GroupName}.{PermissionTypes.Default}";
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";
    public const string Delete = $"{GroupName}.{PermissionTypes.Delete}";

    /// <summary>Join a team through an invitation link.</summary>
    public const string Accept = $"{GroupName}.{PermissionTypes.Accept}";
}
