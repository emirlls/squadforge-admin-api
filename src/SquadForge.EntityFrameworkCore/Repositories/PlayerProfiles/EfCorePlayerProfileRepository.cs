using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.PlayerProfiles;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.PlayerProfiles;

public class EfCorePlayerProfileRepository
    : EfCoreRepository<ISquadForgeDbContext, PlayerProfile, Guid>, IPlayerProfileRepository
{
    public EfCorePlayerProfileRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<PlayerProfile?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(p => p.UserId == userId, GetCancellationToken(cancellationToken));
    }
}
