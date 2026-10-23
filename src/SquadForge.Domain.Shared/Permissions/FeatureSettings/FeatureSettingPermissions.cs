using SquadForge.Constants;

namespace SquadForge.Permissions.FeatureSettings;

/// <summary>Switching app features on and off for everyone. Administrators only.</summary>
public static class FeatureSettingPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.FeatureSettings";

    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    public const string Update = $"{GroupName}.{PermissionTypes.Update}";
}
