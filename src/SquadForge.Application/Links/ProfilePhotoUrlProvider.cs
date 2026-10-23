using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Managers.ProfilePhotos;
using SquadForge.Repositories.ProfilePhotos;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Links;

public class ProfilePhotoUrlProvider : IProfilePhotoUrlProvider, ITransientDependency
{
    private static readonly IReadOnlyDictionary<Guid, string> None = new Dictionary<Guid, string>();

    private readonly ProfilePhotoManager _photoManager;
    private readonly IProfilePhotoRepository _photoRepository;
    private readonly ISquadForgeLinkGenerator _linkGenerator;

    public ProfilePhotoUrlProvider(
        ProfilePhotoManager photoManager,
        IProfilePhotoRepository photoRepository,
        ISquadForgeLinkGenerator linkGenerator)
    {
        _photoManager = photoManager;
        _photoRepository = photoRepository;
        _linkGenerator = linkGenerator;
    }

    public async Task<IReadOnlyDictionary<Guid, string>> GetUrlsAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default
    )
    {
        if (!await _photoManager.IsEnabledAsync())
        {
            return None;
        }

        var photos = await _photoRepository.GetListByUserIdsAsync(userIds, cancellationToken);
        return photos.ToDictionary(p => p.UserId, _linkGenerator.GetProfilePhotoUrl);
    }
}
