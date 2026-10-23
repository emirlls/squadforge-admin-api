using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.ProfilePhotos;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.ProfilePhotos;

public interface IProfilePhotoRepository : IRepository<ProfilePhoto, Guid>
{
    Task<ProfilePhoto?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<List<ProfilePhoto>> GetListByUserIdsAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken = default);
}
