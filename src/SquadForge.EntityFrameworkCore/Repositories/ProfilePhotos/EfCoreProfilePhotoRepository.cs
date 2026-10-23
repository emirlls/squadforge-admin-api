using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.ProfilePhotos;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.ProfilePhotos;

public class EfCoreProfilePhotoRepository
    : EfCoreRepository<ISquadForgeDbContext, ProfilePhoto, Guid>, IProfilePhotoRepository
{
    public EfCoreProfilePhotoRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<ProfilePhoto?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(p => p.UserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<ProfilePhoto>> GetListByUserIdsAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default
    )
    {
        var ids = userIds.Distinct().ToList();
        return await (await GetQueryableAsync())
            .Where(p => ids.Contains(p.UserId))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
