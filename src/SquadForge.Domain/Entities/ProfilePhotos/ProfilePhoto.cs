using System;
using SquadForge.Constants;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.ProfilePhotos;

/// <summary>
/// A user's photo, shown on their player cards in every team they play for. Each upload is stored under a new blob
/// name, which doubles as the version in the photo's URL.
/// </summary>
public class ProfilePhoto : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid UserId { get; private set; }
    public string BlobName { get; private set; } = default!;

    protected ProfilePhoto()
    {
    }

    internal ProfilePhoto(Guid id, Guid userId, string blobName, Guid? tenantId = null) : base(id)
    {
        TenantId = tenantId;
        UserId = userId;
        SetBlobName(blobName);
    }

    internal void Replace(string blobName) => SetBlobName(blobName);

    private void SetBlobName(string blobName)
    {
        BlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName), ProfilePhotoConstants.BlobNameMaxLength);
    }
}
