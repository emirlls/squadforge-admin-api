using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Enums;
using SquadForge.EntityFrameworkCore;
using SquadForge.Models.ScorePredictions;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace SquadForge.Repositories.ScorePredictions;

public class EfCoreScorePredictionRepository
    : EfCoreRepository<ISquadForgeDbContext, ScorePrediction, Guid>, IScorePredictionRepository
{
    public EfCoreScorePredictionRepository(IDbContextProvider<ISquadForgeDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    public async Task<ScorePrediction?> FindByMemberAsync(
        Guid matchId,
        Guid teamMemberId,
        CancellationToken cancellationToken = default
    )
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(p => p.MatchId == matchId && p.TeamMemberId == teamMemberId, GetCancellationToken(cancellationToken));
    }

    public async Task<List<ScorePrediction>> GetListByTeamAsync(
        Guid teamId,
        IEnumerable<Guid> matchIds,
        CancellationToken cancellationToken = default
    )
    {
        var ids = matchIds.ToList();
        return await (await GetQueryableAsync())
            .Where(p => p.TeamId == teamId && ids.Contains(p.MatchId))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<ScorePrediction>> GetListByMatchAsync(Guid matchId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(p => p.MatchId == matchId)
            .ToListAsync(GetCancellationToken(cancellationToken));
    }

    public async Task<List<PredictionStanding>> GetStandingsAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Where(p => p.TeamId == teamId && p.Result != null)
            .GroupBy(p => p.TeamMemberId)
            .Select(g => new PredictionStanding(
                g.Key,
                g.Count(),
                g.Sum(p => p.Points ?? 0),
                g.Count(p => p.Result == PredictionResult.ExactScore),
                g.Count(p => p.Result == PredictionResult.CorrectOutcome)))
            .ToListAsync(GetCancellationToken(cancellationToken));
    }
}
