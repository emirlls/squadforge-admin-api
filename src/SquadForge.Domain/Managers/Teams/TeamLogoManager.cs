using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Blobs;
using SquadForge.Constants;
using SquadForge.Entities.Teams;
using SquadForge.Models.Teams;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Services;
using Volo.Abp.Uow;

namespace SquadForge.Managers.Teams;

/// <summary>
/// Stores team logos in the blob container, without the image's embedded metadata (camera, GPS). Every upload
/// gets a new blob name, so clients and CDNs
/// never serve a stale image; the previous file is removed only after the database change is committed.
/// </summary>
public class TeamLogoManager : DomainService
{
    private const int ReadBufferSize = 81920;

    private readonly IBlobContainer<TeamLogoContainer> _logoContainer;
    private readonly IImageFileInspector _imageFileInspector;
    private readonly IImageMetadataStripper _metadataStripper;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public TeamLogoManager(
        IBlobContainer<TeamLogoContainer> logoContainer,
        IImageFileInspector imageFileInspector,
        IImageMetadataStripper metadataStripper,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _logoContainer = logoContainer;
        _imageFileInspector = imageFileInspector;
        _metadataStripper = metadataStripper;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public async Task SetAsync(Team team, Stream content, CancellationToken cancellationToken = default)
    {
        var bytes = await ReadWithLimitAsync(content, cancellationToken);
        if (bytes.Length == 0)
        {
            throw new BusinessException(ExceptionCodes.TeamLogo.Empty);
        }

        var image = _imageFileInspector.Inspect(bytes)
                    ?? throw new BusinessException(ExceptionCodes.TeamLogo.UnsupportedFormat);
        bytes = _metadataStripper.Strip(bytes, image)
                ?? throw new BusinessException(ExceptionCodes.TeamLogo.UnsupportedFormat);

        var blobName = $"{team.Id:N}/{GuidGenerator.Create():N}{image.Extension}";
        await _logoContainer.SaveAsync(blobName, bytes, overrideExisting: true, cancellationToken);

        var previousBlobName = team.LogoBlobName;
        team.SetLogo(blobName);
        await DeleteAfterCommitAsync(previousBlobName);
    }

    public async Task<TeamLogoFile?> GetAsync(Team team, CancellationToken cancellationToken = default)
    {
        if (team.LogoBlobName is null)
        {
            return null;
        }

        var content = await _logoContainer.GetOrNullAsync(team.LogoBlobName, cancellationToken);
        if (content is null)
        {
            return null;
        }

        var image = ImageFileInfo.FromFileName(team.LogoBlobName) ?? ImageFileInfo.Png;
        return new TeamLogoFile(content, $"{team.Id:N}{image.Extension}", image.ContentType);
    }

    public async Task RemoveAsync(Team team)
    {
        var previousBlobName = team.LogoBlobName;
        if (previousBlobName is null)
        {
            return;
        }

        team.RemoveLogo();
        await DeleteAfterCommitAsync(previousBlobName);
    }

    private async Task DeleteAfterCommitAsync(string? blobName)
    {
        if (blobName is null)
        {
            return;
        }

        var unitOfWork = _unitOfWorkManager.Current;
        if (unitOfWork is null)
        {
            await _logoContainer.DeleteAsync(blobName);
            return;
        }

        unitOfWork.OnCompleted(async () => await _logoContainer.DeleteAsync(blobName));
    }

    private static async Task<byte[]> ReadWithLimitAsync(Stream content, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[ReadBufferSize];
        int read;

        while ((read = await content.ReadAsync(chunk, cancellationToken)) > 0)
        {
            if (buffer.Length + read > TeamLogoConstants.MaxSizeInBytes)
            {
                throw new BusinessException(ExceptionCodes.TeamLogo.TooLarge)
                    .WithData("MaxSizeInMegabytes", TeamLogoConstants.MaxSizeInMegabytes);
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}
