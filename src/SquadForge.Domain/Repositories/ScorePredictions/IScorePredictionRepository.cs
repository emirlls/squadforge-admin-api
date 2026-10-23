using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Models.ScorePredictions;
using Volo.Abp.Domain.Repositories;

namespace SquadForge.Repositories.ScorePredictions;

public interface IScorePredictionRepository : IRepository<ScorePrediction, Guid>
{
    Task<ScorePrediction?> FindByMemberAsync(
        Guid matchId,
        Guid teamMemberId,
        CancellationToken cancellationToken = default
    );

    /// <summary>Predictions of one team for the given matches.</summary>
    Task<List<ScorePrediction>> GetListByTeamAsync(
        Guid teamId,
        IEnumerable<Guid> matchIds,
        CancellationToken cancellationToken = default
    );

    /// <summary>Predictions of both teams for the match.</summary>
    Task<List<ScorePrediction>> GetListByMatchAsync(Guid matchId, CancellationToken cancellationToken = default);

    /// <summary>Totals of every member of the team who has at least one settled prediction.</summary>
    Task<List<PredictionStanding>> GetStandingsAsync(Guid teamId, CancellationToken cancellationToken = default);
}
