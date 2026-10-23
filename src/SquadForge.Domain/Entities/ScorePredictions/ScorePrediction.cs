using System;
using SquadForge.Constants;
using SquadForge.Enums;
using SquadForge.Models.ScorePredictions;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace SquadForge.Entities.ScorePredictions;

/// <summary>
/// A team member's guess of a match score, always as home - away. It is shared with the member's team only and can
/// be changed until kick-off; once the result is official it earns points for the team's leaderboard.
/// </summary>
public class ScorePrediction : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; private set; }
    public Guid MatchId { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid TeamMemberId { get; private set; }
    public Guid UserId { get; private set; }
    public int HomeScore { get; private set; }
    public int AwayScore { get; private set; }

    /// <summary>Null until the match result is official.</summary>
    public PredictionResult? Result { get; private set; }

    public int? Points { get; private set; }

    public bool IsSettled => Result.HasValue;

    protected ScorePrediction()
    {
    }

    internal ScorePrediction(
        Guid id,
        Guid matchId,
        Guid teamId,
        Guid teamMemberId,
        Guid userId,
        int homeScore,
        int awayScore,
        Guid? tenantId = null
    ) : base(id)
    {
        TenantId = tenantId;
        MatchId = matchId;
        TeamId = teamId;
        TeamMemberId = teamMemberId;
        UserId = userId;
        SetScore(homeScore, awayScore);
    }

    internal void ChangeScore(int homeScore, int awayScore) => SetScore(homeScore, awayScore);

    internal void Settle(PredictionScore score)
    {
        Result = score.Result;
        Points = score.Points;
    }

    private void SetScore(int homeScore, int awayScore)
    {
        EnsureValidScore(homeScore);
        EnsureValidScore(awayScore);
        HomeScore = homeScore;
        AwayScore = awayScore;
    }

    private static void EnsureValidScore(int score)
    {
        if (score is < 0 or > MatchConstants.MaxScore)
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidScore).WithData("Max", MatchConstants.MaxScore);
        }
    }
}
