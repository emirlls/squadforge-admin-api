using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.Matches;
using SquadForge.Enums;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.Matches;

public interface IMatchRepository : IRepository<Match, Guid>
{
    Task<Match?> FindByInvitationTokenAsync(
        string token,
        CancellationToken cancellationToken = default
    );

    Task<List<Match>> GetListByTeamAsync(
        Guid teamId,
        MatchStatus? status = null,
        int skipCount = 0,
        int maxResultCount = int.MaxValue,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    Task<long> GetCountByTeamAsync(
        Guid teamId,
        MatchStatus? status = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>Completed matches of the team, most recent first.</summary>
    Task<List<Match>> GetCompletedByTeamAsync(
        Guid teamId,
        bool includeDetails = false,
        CancellationToken cancellationToken = default
    );

    /// <summary>Completed meetings of two teams regardless of who was at home.</summary>
    Task<List<Match>> GetCompletedBetweenAsync(
        Guid teamId,
        Guid opponentTeamId,
        CancellationToken cancellationToken = default
    );

    Task<bool> HasActiveMatchesAsync(
        Guid teamId,
        CancellationToken cancellationToken = default
    );

    /// <summary>Matches of the team that are neither completed nor cancelled.</summary>
    Task<int> GetActiveCountAsync(
        Guid teamId,
        CancellationToken cancellationToken = default
    );
}
