using SquadForge.Constants;
using Volo.Abp.BlobStoring;

namespace SquadForge.Blobs;

/// <summary>Blob container (a MinIO bucket in production) holding team logos.</summary>
[BlobContainerName(TeamLogoConstants.ContainerName)]
public class TeamLogoContainer
{
}
