using Volo.Abp.Authorization.Permissions;

namespace SquadForge.Permissions.ProfilePhotos;

public class ProfilePhotoPermissionDefinitionProvider : SquadForgePermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        AddFeature(
            context,
            ProfilePhotoPermissions.GroupName,
            ProfilePhotoPermissions.Default,
            ProfilePhotoPermissions.Update
        );
    }
}
