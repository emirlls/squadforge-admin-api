using SquadForge.Constants;
using Volo.Abp.BlobStoring;

namespace SquadForge.Blobs;

/// <summary>Blob container holding the users' profile photos.</summary>
[BlobContainerName(ProfilePhotoConstants.ContainerName)]
public class ProfilePhotoContainer
{
}
