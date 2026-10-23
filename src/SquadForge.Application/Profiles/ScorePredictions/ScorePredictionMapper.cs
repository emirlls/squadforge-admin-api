using System;
using System.Collections.Generic;
using System.Linq;
using Riok.Mapperly.Abstractions;
using SquadForge.Dtos.ScorePredictions;
using SquadForge.Entities.Matches;
using SquadForge.Entities.ScorePredictions;
using SquadForge.Entities.Teams;
using SquadForge.Localization;
using SquadForge.Models.ScorePredictions;
using SquadForge.Profiles.Matches;
using SquadForge.Profiles.Polls;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Profiles.ScorePredictions;

/// <summary>
/// Turns a team's predictions into what its members see: everyone's guess for a match, the current user's own one
/// and the leaderboard. Only the team's own predictions are ever shown.
/// </summary>
[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class ScorePredictionMapper : ITransientDependency
{
    private readonly MatchMapper _matchMapper;
    private readonly SquadForgeEnumLocalizer _enumLocalizer;

    public ScorePredictionMapper(MatchMapper matchMapper, SquadForgeEnumLocalizer enumLocalizer)
    {
        _matchMapper = matchMapper;
        _enumLocalizer = enumLocalizer;
    }

    public partial ScoreForecastDto ToDto(ScoreForecast forecast);

    /// <param name="teams">Both teams of the match, for its summary.</param>
    /// <param name="predictions">May hold other matches' predictions; only this match's ones of the team are used.</param>
    public MatchPredictionsDto ToDto(
        Match match,
        IReadOnlyDictionary<Guid, Team> teams,
        Team team,
        IEnumerable<ScorePrediction> predictions,
        Guid currentUserId,
        bool isOpen)
    {
        var teamPredictions = predictions
            .Where(p => p.MatchId == match.Id && p.TeamId == team.Id)
            .OrderByDescending(p => p.Points)
            .ThenBy(p => p.CreationTime)
            .ToList();
        var myMemberId = team.FindMemberByUserId(currentUserId)?.Id;
        var myPrediction = teamPredictions.FirstOrDefault(p => p.TeamMemberId == myMemberId);

        return new MatchPredictionsDto(
            _matchMapper.ToSummaryDto(match, teams),
            team.Id,
            match.GetSide(team.Id),
            isOpen,
            myPrediction is null ? null : ToDto(myPrediction, team),
            teamPredictions.Select(p => ToDto(p, team)).ToList()
        );
    }

    /// <summary>Current members ranked by points, then by exact scores; members who left the team drop out.</summary>
    public List<PredictionStandingDto> ToLeaderboard(Team team, IEnumerable<PredictionStanding> standings)
    {
        var rows = standings
            .Select(standing => (Standing: standing, Member: team.Members.FirstOrDefault(m => m.Id == standing.TeamMemberId)))
            .Where(row => row.Member is not null)
            .OrderByDescending(row => row.Standing.Points)
            .ThenByDescending(row => row.Standing.ExactScores)
            .ThenBy(row => row.Member!.DisplayName)
            .ToList();
        var ordered = rows.Select(row => row.Standing).ToList();

        return rows
            .Select((row, index) => new PredictionStandingDto(
                GetRank(ordered, index),
                row.Member!.Id,
                row.Member.DisplayName,
                row.Member.ShirtNumber,
                row.Standing.Points,
                row.Standing.Predictions,
                row.Standing.ExactScores,
                row.Standing.CorrectOutcomes))
            .ToList();
    }

    private ScorePredictionDto ToDto(ScorePrediction prediction, Team team)
    {
        var member = team.Members.FirstOrDefault(m => m.Id == prediction.TeamMemberId);
        return new ScorePredictionDto(
            prediction.TeamMemberId,
            member?.DisplayName ?? _enumLocalizer.Localize(PollMapper.FormerPlayerKey),
            member?.ShirtNumber,
            prediction.HomeScore,
            prediction.AwayScore,
            prediction.Result,
            prediction.Points,
            prediction.LastModificationTime ?? prediction.CreationTime
        );
    }

    /// <summary>Standard competition ranking (1, 1, 3): ties on points and exact scores share the better rank.</summary>
    private static int GetRank(IReadOnlyList<PredictionStanding> ordered, int index)
    {
        var rank = index;
        while (rank > 0
               && ordered[rank - 1].Points == ordered[index].Points
               && ordered[rank - 1].ExactScores == ordered[index].ExactScores)
        {
            rank--;
        }

        return rank + 1;
    }
}
