using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Teams;
using SquadForge.EntityFrameworkCore;
using SquadForge.Extensions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Teams;

public class EfCoreTeamRepository : EfCoreRepository<ISquadForgeDbContext, Team, Guid>, ITeamRepository
{
    public EfCoreTeamRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<Team>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<List<Team>> GetListByMemberUserIdAsync(
        Guid userId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .Where(t => t.Members.Any(m => m.UserId == userId))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Team>> GetListByIdsAsync(
        IEnumerable<Guid> ids,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        var idList = ids.Distinct().ToList();
        return await (await GetQueryableAsync())
            .IncludeDetails(includeDetails)
            .Where(t => idList.Contains(t.Id))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Team>> GetPagedListAsync(
        string? filter,
        int skipCount,
        int maxResultCount,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), filter)
            .IncludeDetails(includeDetails)
            .OrderBy(t => t.Name)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountAsync(string? filter, CancellationToken cancellationToken = default)
    {
        return await ApplyFilter(await GetQueryableAsync(), filter)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<int> CountCoachedByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .CountAsync(t => t.HeadCoachUserId == userId, GetCancellationToken(cancellationToken));
    }

    public async Task<bool> IsMemberAsync(Guid teamId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(t => t.Id == teamId && t.Members.Any(m => m.UserId == userId), GetCancellationToken(cancellationToken));
    }

    private static IQueryable<Team> ApplyFilter(IQueryable<Team> query, string? filter)
    {
        var term = filter.TrimToNull()?.ToLower();
        return term is null
            ? query
            : query.Where(t => t.Name.ToLower().Contains(term) || (t.ShortName != null && t.ShortName.ToLower().Contains(term)));
    }
}
