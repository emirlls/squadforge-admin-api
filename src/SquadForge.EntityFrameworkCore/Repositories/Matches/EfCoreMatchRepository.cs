using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Matches;
using SquadForge.Enums;
using SquadForge.EntityFrameworkCore;
using SquadForge.Extensions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Matches;

public class EfCoreMatchRepository : EfCoreRepository<ISquadForgeDbContext, Match, Guid>, IMatchRepository
{
    private static readonly MatchStatus[] ActiveStatuses =
    [
        MatchStatus.AwaitingOpponent,
        MatchStatus.Scheduled,
        MatchStatus.ResultPending
    ];

    public EfCoreMatchRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<Match>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<Match?> FindByInvitationTokenAsync(string token, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .IncludeDetails()
            .FirstOrDefaultAsync(m => m.InvitationToken == token, GetCancellationToken(cancellationToken));
    }

    public async Task<List<Match>> GetListByTeamAsync(
        Guid teamId,
        MatchStatus? status = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, status)
            .IncludeDetails(includeDetails)
            .OrderByDescending(m => m.KickoffAt ?? m.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByTeamAsync(
        Guid teamId,
        MatchStatus? status = null,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, status)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Match>> GetListByStatusesAsync(
        Guid teamId,
        IReadOnlyCollection<MatchStatus> statuses,
        bool soonestFirst,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplyFilter(await GetQueryableAsync(), teamId, statuses);
        query = soonestFirst
            ? query.OrderBy(m => m.KickoffAt ?? m.CreationTime)
            : query.OrderByDescending(m => m.KickoffAt ?? m.CreationTime);

        return await query
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByStatusesAsync(
        Guid teamId,
        IReadOnlyCollection<MatchStatus> statuses,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, statuses)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Match>> GetCompletedByTeamAsync(
        Guid teamId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, MatchStatus.Completed)
            .IncludeDetails(includeDetails)
            .OrderByDescending(m => m.CompletedAt)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Match>> GetCompletedBetweenAsync(
        Guid teamId,
        Guid opponentTeamId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(m => m.Status == MatchStatus.Completed
                        && ((m.HomeTeamId == teamId && m.AwayTeamId == opponentTeamId)
                            || (m.HomeTeamId == opponentTeamId && m.AwayTeamId == teamId)))
            .OrderByDescending(m => m.CompletedAt)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<bool> HasActiveMatchesAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(m => (m.HomeTeamId == teamId || m.AwayTeamId == teamId) && ActiveStatuses.Contains(m.Status),
                GetCancellationToken(cancellationToken));
    }

    public async Task<int> GetActiveCountAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .CountAsync(m => (m.HomeTeamId == teamId || m.AwayTeamId == teamId) && ActiveStatuses.Contains(m.Status),
                GetCancellationToken(cancellationToken));
    }

    private static IQueryable<Match> ApplyFilter(IQueryable<Match> query, Guid teamId, MatchStatus? status)
    {
        query = query.Where(m => m.HomeTeamId == teamId || m.AwayTeamId == teamId);
        return status.HasValue ? query.Where(m => m.Status == status.Value) : query;
    }

    private static IQueryable<Match> ApplyFilter(IQueryable<Match> query, Guid teamId, IReadOnlyCollection<MatchStatus> statuses)
    {
        return query.Where(m => (m.HomeTeamId == teamId || m.AwayTeamId == teamId) && statuses.Contains(m.Status));
    }
}
