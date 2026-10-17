using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Polls;
using SquadForge.Enums;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Polls;

public interface IPollRepository : IRepository<Poll, Guid>
{
    Task<List<Poll>> GetListByTeamAsync(
        Guid teamId,
        PollStatus? status = null,
        PollPurpose? purpose = null,
        Guid? matchId = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    Task<long> GetCountByTeamAsync(
        Guid teamId,
        PollStatus? status = null,
        PollPurpose? purpose = null,
        Guid? matchId = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Open polls whose deadline has passed, oldest first.</summary>
    Task<List<Guid>> GetDueIdsAsync(
        DateTime now,
        int maxCount,
        CancellationToken cancellationToken = default
    );

    /// <summary>Closed match reviews of the team with their questions and results, for statistics.</summary>
    Task<List<Poll>> GetClosedMatchReviewsAsync(
        Guid teamId,
        Guid? matchId = null,
        CancellationToken cancellationToken = default
    );
}
