using SquadForge.Constants;

namespace SquadForge.Permissions.ProfilePhotos;

public static class ProfilePhotoPermissions
{
    public const string GroupName = $"{SquadForgePermissions.Prefix}.ProfilePhotos";

    /// <summary>See whether profile photos are on and the user's own photo.</summary>
    public const string Default = $"{GroupName}.{PermissionTypes.Default}";

    /// <summary>Upload or remove the user's own photo.</summary>
    public const string Update = $"{GroupName}.{PermissionTypes.Update}";
}
