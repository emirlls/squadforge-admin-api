using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.TeamInvitations;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.TeamInvitations;

public class EfCoreTeamInvitationRepository
    : EfCoreRepository<ISquadForgeDbContext, TeamInvitation, Guid>, ITeamInvitationRepository
{
    public EfCoreTeamInvitationRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<TeamInvitation?> FindByTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(i => i.Token == token, GetCancellationToken(cancellationToken));
    }

    public async Task<List<TeamInvitation>> GetUsableListAsync(
        Guid teamId,
        DateTime now,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(i => i.TeamId == teamId
                        && !i.IsRevoked
                        && i.ExpiresAt > now
                        && (i.MaxUses == null || i.UseCount < i.MaxUses))
            .OrderByDescending(i => i.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
