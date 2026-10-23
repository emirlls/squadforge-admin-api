using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Blobs;
using SquadForge.Constants;
using SquadForge.Entities.ProfilePhotos;
using SquadForge.Models.ProfilePhotos;
using SquadForge.Repositories.ProfilePhotos;
using SquadForge.Settings;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Domain.Services;
using Volo.Abp.Settings;
using Volo.Abp.Uow;

namespace SquadForge.Managers.ProfilePhotos;

/// <summary>
/// Profile photos exist only while an administrator has the feature switched on: uploads are refused and photos are
/// not served while it is off, so the app looks exactly as it did before. Users can always remove their photo.
/// </summary>
public class ProfilePhotoManager : DomainService
{
    private static readonly ImageUploadRules UploadRules = new(
        ProfilePhotoConstants.MaxSizeInMegabytes,
        ExceptionCodes.ProfilePhoto.Empty,
        ExceptionCodes.ProfilePhoto.TooLarge,
        ExceptionCodes.ProfilePhoto.UnsupportedFormat
    );

    private readonly IProfilePhotoRepository _photoRepository;
    private readonly IBlobContainer<ProfilePhotoContainer> _photoContainer;
    private readonly ImageUploadProcessor _imageUploadProcessor;
    private readonly ISettingProvider _settingProvider;
    private readonly IUnitOfWorkManager _unitOfWorkManager;

    public ProfilePhotoManager(
        IProfilePhotoRepository photoRepository,
        IBlobContainer<ProfilePhotoContainer> photoContainer,
        ImageUploadProcessor imageUploadProcessor,
        ISettingProvider settingProvider,
        IUnitOfWorkManager unitOfWorkManager
    )
    {
        _photoRepository = photoRepository;
        _photoContainer = photoContainer;
        _imageUploadProcessor = imageUploadProcessor;
        _settingProvider = settingProvider;
        _unitOfWorkManager = unitOfWorkManager;
    }

    public Task<bool> IsEnabledAsync() => _settingProvider.IsTrueAsync(SquadForgeSettings.ProfilePhotosEnabled);

    public async Task<ProfilePhoto> SetAsync(Guid userId, Stream content, CancellationToken cancellationToken = default)
    {
        if (!await IsEnabledAsync())
        {
            throw new BusinessException(ExceptionCodes.ProfilePhoto.Disabled);
        }

        var image = await _imageUploadProcessor.ProcessAsync(content, UploadRules, cancellationToken);
        var blobName = $"{userId:N}/{GuidGenerator.Create():N}{image.Info.Extension}";
        await _photoContainer.SaveAsync(blobName, image.Content, overrideExisting: true, cancellationToken);

        var photo = await _photoRepository.FindByUserIdAsync(userId, cancellationToken);
        if (photo is null)
        {
            photo = new ProfilePhoto(GuidGenerator.Create(), userId, blobName, CurrentTenant.Id);
            return await _photoRepository.InsertAsync(photo, autoSave: true, cancellationToken);
        }

        var previousBlobName = photo.BlobName;
        photo.Replace(blobName);
        await _photoRepository.UpdateAsync(photo, autoSave: true, cancellationToken);
        await DeleteAfterCommitAsync(previousBlobName);
        return photo;
    }

    public async Task RemoveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var photo = await _photoRepository.FindByUserIdAsync(userId, cancellationToken);
        if (photo is null)
        {
            return;
        }

        await _photoRepository.DeleteAsync(photo, autoSave: true, cancellationToken);
        await DeleteAfterCommitAsync(photo.BlobName);
    }

    /// <returns><c>null</c> when the user has no photo or the feature is off.</returns>
    public async Task<ProfilePhotoFile?> GetFileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (!await IsEnabledAsync())
        {
            return null;
        }

        var photo = await _photoRepository.FindByUserIdAsync(userId, cancellationToken);
        var content = photo is null ? null : await _photoContainer.GetOrNullAsync(photo.BlobName, cancellationToken);
        if (content is null)
        {
            return null;
        }

        var image = ImageFileInfo.FromFileName(photo!.BlobName) ?? ImageFileInfo.Jpeg;
        return new ProfilePhotoFile(content, $"{userId:N}{image.Extension}", image.ContentType);
    }

    private async Task DeleteAfterCommitAsync(string blobName)
    {
        var unitOfWork = _unitOfWorkManager.Current;
        if (unitOfWork is null)
        {
            await _photoContainer.DeleteAsync(blobName);
            return;
        }

        unitOfWork.OnCompleted(async () => await _photoContainer.DeleteAsync(blobName));
    }
}
