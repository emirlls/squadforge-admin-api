using SquadForge.Constants;

namespace SquadForge.Permissions.Polls;

public static class PollPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.Polls";

    /// <summary>View polls and their results.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Open skill assessments and post-match surveys.</summary>
    public const string Create = $"{GroupName}.{PermissionTypes.Create}";
    public const string Vote = $"{GroupName}.{PermissionTypes.Vote}";

    /// <summary>Close, cancel or extend a poll.</summary>
    public const string Manage = $"{GroupName}.{PermissionTypes.Manage}";
}
