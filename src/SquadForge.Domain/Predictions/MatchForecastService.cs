using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SquadForge.Constants;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Teams;
using SquadForge.Models.ScorePredictions;
using SquadForge.Ratings;
using SquadForge.Repositories.Matches;
using SquadForge.Repositories.Teams;
using Volo.Abp;
using Volo.Abp.Domain.Services;

namespace SquadForge.Predictions;

/// <summary>Gathers what is known about both teams of a match and asks the forecaster for the likely score.</summary>
public class MatchForecastService : DomainService
{
    private readonly IMatchRepository _matchRepository;
    private readonly ITeamRepository _teamRepository;
    private readonly IMatchForecaster _forecaster;
    private readonly IPlayerRatingCalculator _ratingCalculator;

    public MatchForecastService(
        IMatchRepository matchRepository,
        ITeamRepository teamRepository,
        IMatchForecaster forecaster,
        IPlayerRatingCalculator ratingCalculator)
    {
        _matchRepository = matchRepository;
        _teamRepository = teamRepository;
        _forecaster = forecaster;
        _ratingCalculator = ratingCalculator;
    }

    /// <param name="match">Loaded with its details, so the team sheets can be used.</param>
    public async Task<ScoreForecast> ForecastAsync(Match match, CancellationToken cancellationToken = default)
    {
        var awayTeamId = match.AwayTeamId ?? throw new BusinessException(ExceptionCodes.ScorePrediction.NotOpenYet);
        var teams = (await _teamRepository.GetListByIdsAsync([match.HomeTeamId, awayTeamId], includeDetails: true, cancellationToken))
            .ToDictionary(t => t.Id);

        var input = new MatchForecastInput(
            match.Format,
            await GetFormAsync(match, teams[match.HomeTeamId], cancellationToken),
            await GetFormAsync(match, teams[awayTeamId], cancellationToken),
            await GetHeadToHeadAsync(match.HomeTeamId, awayTeamId, cancellationToken)
        );

        return _forecaster.Forecast(input);
    }

    private async Task<TeamForm> GetFormAsync(Match match, Team team, CancellationToken cancellationToken)
    {
        var results = (await _matchRepository.GetCompletedByTeamAsync(team.Id, cancellationToken: cancellationToken))
            .Take(ScorePredictionConstants.ForecastRecentMatches)
            .Select(m => ToGoalRecord(m, team.Id))
            .ToList();

        return new TeamForm(results, GetSquadRating(match, team));
    }

    private async Task<List<GoalRecord>> GetHeadToHeadAsync(Guid homeTeamId, Guid awayTeamId, CancellationToken cancellationToken)
    {
        return (await _matchRepository.GetCompletedBetweenAsync(homeTeamId, awayTeamId, cancellationToken))
            .Take(ScorePredictionConstants.ForecastRecentMatches)
            .Select(m => ToGoalRecord(m, homeTeamId))
            .ToList();
    }

    /// <summary>The starters on the team sheet once the coach has picked them, otherwise the best-rated members.</summary>
    private decimal? GetSquadRating(Match match, Team team)
    {
        var starterIds = match.GetParticipants(team.Id).Where(p => p.IsStarter).Select(p => p.TeamMemberId).ToHashSet();
        var ratings = team.Members
            .Where(m => starterIds.Count == 0 || starterIds.Contains(m.Id))
            .Select(_ratingCalculator.CalculateOverall)
            .OrderByDescending(rating => rating)
            .Take((int)match.Format)
            .ToList();

        return ratings.Count == 0 ? null : ratings.Average();
    }

    private static GoalRecord ToGoalRecord(Match match, Guid teamId)
    {
        return new GoalRecord(match.GetGoalsFor(teamId)!.Value, match.GetGoalsAgainst(teamId)!.Value);
    }
}
