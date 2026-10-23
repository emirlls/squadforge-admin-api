using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Predictions;
using SquadForge.Repositories.ScorePredictions;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace SquadForge.Managers.ScorePredictions;

public class ScorePredictionManager : DomainService
{
    private readonly IScorePredictionRepository _predictionRepository;
    private readonly IPredictionScoringStrategy _scoringStrategy;

    public ScorePredictionManager(
        IScorePredictionRepository predictionRepository,
        IPredictionScoringStrategy scoringStrategy)
    {
        _predictionRepository = predictionRepository;
        _scoringStrategy = scoringStrategy;
    }

    public bool IsOpenFor(Match match) => IsOpenAt(match, Clock.Now);

    /// <summary>
    /// Predictions open once the opponent is known and lock at kick-off. Without a kick-off time they stay open until a
    /// score is reported.
    /// </summary>
    internal static bool IsOpenAt(Match match, DateTime now)
    {
        return match.Status == MatchStatus.Scheduled && (match.KickoffAt is null || now < match.KickoffAt);
    }

    /// <summary>Records the member's prediction or replaces their previous one.</summary>
    public async Task<ScorePrediction> SubmitAsync(
        Match match,
        Team team,
        Guid userId,
        int homeScore,
        int awayScore,
        CancellationToken cancellationToken = default
    )
    {
        if (!match.IsParticipant(team.Id))
        {
            throw new BusinessException(ExceptionCodes.Match.NotParticipantMember);
        }

        var member = team.GetMemberByUserId(userId);
        EnsureIsOpen(match);

        var prediction = await _predictionRepository.FindByMemberAsync(match.Id, member.Id, cancellationToken);
        if (prediction is null)
        {
            prediction = new ScorePrediction(GuidGenerator.Create(), match.Id, team.Id, member.Id, userId, homeScore, awayScore, match.TenantId);
            return await _predictionRepository.InsertAsync(prediction, autoSave: true, cancellationToken);
        }

        prediction.ChangeScore(homeScore, awayScore);
        return await _predictionRepository.UpdateAsync(prediction, autoSave: true, cancellationToken);
    }

    /// <summary>Awards the points of every prediction once the match result is official.</summary>
    public async Task<IReadOnlyList<ScorePrediction>> SettleAsync(Match match, CancellationToken cancellationToken = default)
    {
        if (match.Status != MatchStatus.Completed)
        {
            throw new BusinessException(ExceptionCodes.Match.InvalidStatus).WithData("Status", match.Status);
        }

        var predictions = await _predictionRepository.GetListByMatchAsync(match.Id, cancellationToken);
        foreach (var prediction in predictions)
        {
            prediction.Settle(_scoringStrategy.Score(
                prediction.HomeScore,
                prediction.AwayScore,
                match.HomeScore!.Value,
                match.AwayScore!.Value));
        }

        await _predictionRepository.UpdateManyAsync(predictions, autoSave: true, cancellationToken);
        return predictions;
    }

    private void EnsureIsOpen(Match match)
    {
        if (match.Status == MatchStatus.AwaitingOpponent)
        {
            throw new BusinessException(ExceptionCodes.ScorePrediction.NotOpenYet);
        }

        if (!IsOpenFor(match))
        {
            throw new BusinessException(ExceptionCodes.ScorePrediction.Closed);
        }
    }
}
