using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using SquadForge.EntityFrameworkCore;
using SquadForge.Extensions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.Polls;

public class EfCorePollRepository : EfCoreRepository<ISquadForgeDbContext, Poll, Guid>, IPollRepository
{
    public EfCorePollRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<Poll>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<List<Poll>> GetListByTeamAsync(
        Guid teamId,
        PollStatus? status = null,
        PollPurpose? purpose = null,
        Guid? matchId = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, status, purpose, matchId)
            .IncludeDetails(includeDetails)
            .OrderByDescending(p => p.CreationTime)
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByTeamAsync(
        Guid teamId,
        PollStatus? status = null,
        PollPurpose? purpose = null,
        Guid? matchId = null,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, status, purpose, matchId)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Guid>> GetDueIdsAsync(DateTime now, int maxCount, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(p => p.Status == PollStatus.Open && p.ClosesAt <= now)
            .OrderBy(p => p.ClosesAt)
            .Select(p => p.Id)
            .Take(maxCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<Poll>> GetClosedMatchReviewsAsync(
        Guid teamId,
        Guid? matchId = null,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, PollStatus.Closed, PollPurpose.MatchReview, matchId)
            .IncludeDetails()
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    private static IQueryable<Poll> ApplyFilter(
        IQueryable<Poll> query,
        Guid teamId,
        PollStatus? status,
        PollPurpose? purpose,
        Guid? matchId
    )
    {
        query = query.Where(p => p.TeamId == teamId);

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        if (purpose.HasValue)
        {
            query = query.Where(p => p.Purpose == purpose.Value);
        }

        if (matchId.HasValue)
        {
            query = query.Where(p => p.MatchId == matchId.Value);
        }

        return query;
    }
}
