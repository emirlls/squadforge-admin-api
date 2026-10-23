using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Board;
using SquadForge.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Board;

public class EfCoreBoardListingRepository
    : EfCoreRepository<ISquadForgeDbContext, BoardListing, Guid>, IBoardListingRepository
{
    public EfCoreBoardListingRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<List<BoardListing>> GetOpenListByCityAsync(
        int cityCode,
        DateTime now,
        IReadOnlyCollection<Guid> excludedTeamIds,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetOpenByCityQueryAsync(cityCode, now, excludedTeamIds))
            .OrderBy(l => l.StartsAt == null)
            .ThenBy(l => l.StartsAt)
            .ThenByDescending(l => l.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetOpenCountByCityAsync(
        int cityCode,
        DateTime now,
        IReadOnlyCollection<Guid> excludedTeamIds,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetOpenByCityQueryAsync(cityCode, now, excludedTeamIds))
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<BoardListing>> GetListByTeamAsync(
        Guid teamId,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(l => l.TeamId == teamId)
            .OrderByDescending(l => l.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByTeamAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .LongCountAsync(l => l.TeamId == teamId, GetCancellationToken(cancellationToken));
    }

    public async Task<int> GetOpenCountByTeamAsync(Guid teamId, DateTime now, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .CountAsync(l => l.TeamId == teamId && l.ClosedAt == null && l.ExpiresAt > now, GetCancellationToken(cancellationToken));
    }

    /// <summary>The teams' soft-delete filter applies to the subquery, so listings of deleted teams drop out.</summary>
    private async Task<IQueryable<BoardListing>> GetOpenByCityQueryAsync(
        int cityCode,
        DateTime now,
        IReadOnlyCollection<Guid> excludedTeamIds)
    {
        var dbContext = await GetDbContextAsync();
        return (await GetQueryableAsync())
            .Where(l => l.CityCode == cityCode && l.ClosedAt == null && l.ExpiresAt > now)
            .Where(l => !excludedTeamIds.Contains(l.TeamId))
            .Where(l => dbContext.Teams.Any(t => t.Id == l.TeamId));
    }
}
