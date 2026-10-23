using System;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Dtos.ProfilePhotos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace SquadForge.Services.ProfilePhotos;

public interface IProfilePhotoAppService : IApplicationService
{
    Task<ProfilePhotoDto> GetMineAsync(CancellationToken cancellationToken = default);

    Task<ProfilePhotoDto> UploadMineAsync(IRemoteStreamContent file, CancellationToken cancellationToken = default);

    Task DeleteMineAsync(CancellationToken cancellationToken = default);

    Task<IRemoteStreamContent> GetFileAsync(Guid userId, CancellationToken cancellationToken = default);
}
