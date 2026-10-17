using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Lineups;
using SquadForge.EntityFrameworkCore;
using SquadForge.Extensions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Lineups;

public class EfCoreLineupRepository : EfCoreRepository<ISquadForgeDbContext, Lineup, Guid>, ILineupRepository
{
    public EfCoreLineupRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<Lineup>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<List<Lineup>> GetListByTeamAsync(
        Guid teamId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .Where(l => l.TeamId == teamId)
            .OrderByDescending(l => l.LastModificationTime ?? l.CreationTime)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Lineup>> GetListContainingMemberAsync(
        Guid teamId,
        Guid memberId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .Where(l => l.TeamId == teamId
                        && (l.CaptainMemberId == memberId
                            || l.Slots.Any(s => s.TeamMemberId == memberId)
                            || l.Substitutes.Any(s => s.TeamMemberId == memberId)))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
