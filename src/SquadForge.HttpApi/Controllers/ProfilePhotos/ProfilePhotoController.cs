using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SquadForge.Constants;
using SquadForge.Dtos.ProfilePhotos;
using SquadForge.Permissions.ProfilePhotos;
using SquadForge.Services.ProfilePhotos;
using Volo.Abp;
using Volo.Abp.Content;

namespace SquadForge.Controllers.ProfilePhotos;

[Authorize]
[RemoteService(Name = SquadForgeRemoteServiceConsts.RemoteServiceName)]
[Area(SquadForgeRemoteServiceConsts.ModuleName)]
[Route(SquadForgeRemoteServiceConsts.RoutePrefix)]
public class ProfilePhotoController : SquadForgeController, IProfilePhotoAppService
{
    private const int PhotoCacheSeconds = 7 * 24 * 60 * 60;
    private const long PhotoRequestSizeLimit = ProfilePhotoConstants.MaxSizeInBytes + 64 * 1024;

    private readonly IProfilePhotoAppService _profilePhotoAppService;

    public ProfilePhotoController(IProfilePhotoAppService profilePhotoAppService)
    {
        _profilePhotoAppService = profilePhotoAppService;
    }

    /// <summary>Whether profile photos are switched on, and the current user's photo.</summary>
    [HttpGet("profile/photo")]
    [Authorize(ProfilePhotoPermissions.Default)]
    public Task<ProfilePhotoDto> GetMineAsync(CancellationToken cancellationToken = default)
        => _profilePhotoAppService.GetMineAsync(cancellationToken);

    /// <summary>Uploads the current user's photo (PNG, JPEG or WEBP, max 5 MB). Only while the feature is switched on.</summary>
    [HttpPost("profile/photo")]
    [RequestSizeLimit(PhotoRequestSizeLimit)]
    [Authorize(ProfilePhotoPermissions.Update)]
    public Task<ProfilePhotoDto> UploadMineAsync(
        [FromForm] IRemoteStreamContent file,
        CancellationToken cancellationToken = default)
        => _profilePhotoAppService.UploadMineAsync(file, cancellationToken);

    /// <summary>Removes the current user's photo.</summary>
    [HttpDelete("profile/photo")]
    [Authorize(ProfilePhotoPermissions.Update)]
    public Task DeleteMineAsync(CancellationToken cancellationToken = default)
        => _profilePhotoAppService.DeleteMineAsync(cancellationToken);

    /// <summary>Streams a user's photo. Public and cacheable: photo URLs change whenever the image changes.</summary>
    [AllowAnonymous]
    [HttpGet("users/{userId:guid}/photo")]
    public async Task<IRemoteStreamContent> GetFileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var photo = await _profilePhotoAppService.GetFileAsync(userId, cancellationToken);
        Response.Headers.CacheControl = $"public, max-age={PhotoCacheSeconds}";
        return photo;
    }
}
