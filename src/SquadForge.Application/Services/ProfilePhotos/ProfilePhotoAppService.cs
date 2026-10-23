using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using SquadForge.Constants;
using SquadForge.Dtos.ProfilePhotos;
using SquadForge.Links;
using SquadForge.Managers.ProfilePhotos;
using SquadForge.Permissions.ProfilePhotos;
using Volo.Abp;
using Volo.Abp.Content;
using Volo.Abp.Users;

namespace SquadForge.Services.ProfilePhotos;

[Authorize]
public class ProfilePhotoAppService : SquadForgeAppService, IProfilePhotoAppService
{
    private readonly ProfilePhotoManager _photoManager;
    private readonly IProfilePhotoUrlProvider _photoUrlProvider;

    public ProfilePhotoAppService(ProfilePhotoManager photoManager, IProfilePhotoUrlProvider photoUrlProvider)
    {
        _photoManager = photoManager;
        _photoUrlProvider = photoUrlProvider;
    }

    [Authorize(ProfilePhotoPermissions.Default)]
    public async Task<ProfilePhotoDto> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var userId = CurrentUser.GetId();
        var photoUrls = await _photoUrlProvider.GetUrlsAsync([userId], cancellationToken);

        return new ProfilePhotoDto(await _photoManager.IsEnabledAsync(), photoUrls.GetValueOrDefault(userId));
    }

    [Authorize(ProfilePhotoPermissions.Update)]
    public async Task<ProfilePhotoDto> UploadMineAsync(IRemoteStreamContent file, CancellationToken cancellationToken = default)
    {
        await using (var content = file.GetStream())
        {
            await _photoManager.SetAsync(CurrentUser.GetId(), content, cancellationToken);
        }

        return await GetMineAsync(cancellationToken);
    }

    /// <summary>Allowed even while the feature is off, so users can always take their photo down.</summary>
    [Authorize(ProfilePhotoPermissions.Update)]
    public Task DeleteMineAsync(CancellationToken cancellationToken = default)
    {
        return _photoManager.RemoveAsync(CurrentUser.GetId(), cancellationToken);
    }

    [AllowAnonymous]
    public async Task<IRemoteStreamContent> GetFileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var photo = await _photoManager.GetFileAsync(userId, cancellationToken)
                    ?? throw new BusinessException(ExceptionCodes.ProfilePhoto.NotFound);

        return new RemoteStreamContent(photo.Content, photo.FileName, photo.ContentType);
    }
}
