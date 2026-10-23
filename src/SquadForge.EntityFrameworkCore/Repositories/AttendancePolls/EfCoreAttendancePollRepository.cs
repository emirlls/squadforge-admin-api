using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.AttendancePolls;
using SquadForge.EntityFrameworkCore;
using SquadForge.Extensions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.AttendancePolls;

public class EfCoreAttendancePollRepository
    : EfCoreRepository<ISquadForgeDbContext, AttendancePoll, Guid>, IAttendancePollRepository
{
    public EfCoreAttendancePollRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public override async Task<IQueryable<AttendancePoll>> WithDetailsAsync()
    {
        return (await GetQueryableAsync()).IncludeDetails();
    }

    public async Task<List<AttendancePoll>> GetListByTeamAsync(
        Guid teamId,
        DateTime now,
        bool? upcoming = null,
        Guid? matchId = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    )
    {
        var query = ApplyFilter((await GetQueryableAsync()).IncludeDetails(includeDetails), teamId, now, upcoming, matchId);
        query = upcoming == true
            ? query.OrderBy(p => p.StartsAt)
            : query.OrderByDescending(p => p.StartsAt);

        return await query
            .Skip(skipCount)
            .Take(maxResultCount)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<long> GetCountByTeamAsync(
        Guid teamId,
        DateTime now,
        bool? upcoming = null,
        Guid? matchId = null,
        CancellationToken cancellationToken = default
    )
    {
        return await ApplyFilter(await GetQueryableAsync(), teamId, now, upcoming, matchId)
            .LongCountAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<AttendancePoll>> GetActiveListByMatchAsync(
        Guid matchId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .Where(p => p.MatchId == matchId && p.CancelledAt == null)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    private static IQueryable<AttendancePoll> ApplyFilter(
        IQueryable<AttendancePoll> query,
        Guid teamId,
        DateTime now,
        bool? upcoming,
        Guid? matchId)
    {
        query = query.Where(p => p.TeamId == teamId);

        if (matchId.HasValue)
        {
            query = query.Where(p => p.MatchId == matchId);
        }

        return upcoming switch
        {
            true => query.Where(p => p.CancelledAt == null && p.StartsAt > now),
            false => query.Where(p => p.CancelledAt != null || p.StartsAt <= now),
            null => query
        };
    }
}
