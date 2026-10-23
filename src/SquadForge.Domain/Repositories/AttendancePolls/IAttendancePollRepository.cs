using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.AttendancePolls;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.AttendancePolls;

public interface IAttendancePollRepository : IRepository<AttendancePoll, Guid>
{
    /// <param name="upcoming">
    /// <c>true</c>: not cancelled and not started yet, soonest first. <c>false</c>: started or cancelled, latest first.
    /// <c>null</c>: all, latest first.
    /// </param>
    Task<List<AttendancePoll>> GetListByTeamAsync(
        Guid teamId,
        DateTime now,
        bool? upcoming = null,
        Guid? matchId = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    Task<long> GetCountByTeamAsync(
        Guid teamId,
        DateTime now,
        bool? upcoming = null,
        Guid? matchId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>The polls of both teams that are linked to the match and not cancelled.</summary>
    Task<List<AttendancePoll>> GetActiveListByMatchAsync(Guid matchId, CancellationToken cancellationToken = default);
}
