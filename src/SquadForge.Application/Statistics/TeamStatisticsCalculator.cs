using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Dtos.Statistics;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Localization;
using SquadForge.Profiles.Polls;
using SquadForge.Ratings;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Statistics;

/// <summary>
/// Season table of a team: results from confirmed scores, awards and match ratings from the
/// post-match polls, and skill-based strength from the voted ratings.
/// </summary>
public class TeamStatisticsCalculator : ITransientDependency
{
    private const int FormLength = 5;
    private const int PointsForWin = 3;
    private const int PointsForDraw = 1;

    private readonly IPlayerRatingCalculator _ratingCalculator;
    private readonly SquadForgeEnumLocalizer _enumLocalizer;

    public TeamStatisticsCalculator(IPlayerRatingCalculator ratingCalculator, SquadForgeEnumLocalizer enumLocalizer)
    {
        _ratingCalculator = ratingCalculator;
        _enumLocalizer = enumLocalizer;
    }

    /// <param name="completedMatches">Completed matches of the team, most recent first.</param>
    /// <param name="closedMatchReviews">The team's closed post-match polls.</param>
    public TeamStatisticsDto Calculate(
        Team team,
        IReadOnlyList<Match> completedMatches,
        IReadOnlyList<Poll> closedMatchReviews,
        DateTime now
    )
    {
        var facts = MatchReviewFacts.From(closedMatchReviews);

        var overallRatings = team.Members.ToDictionary(m => m.Id, _ratingCalculator.CalculateOverall);
        var squadStrength = overallRatings.Count == 0 ? 0 : Math.Round(overallRatings.Values.Average(), 2);

        var players = team.Members
            .Select(member => BuildPlayerStatistics(member, overallRatings[member.Id], completedMatches, facts))
            .OrderByDescending(p => p.Awards)
            .ThenByDescending(p => p.AverageMatchRating ?? 0)
            .ThenByDescending(p => p.OverallRating)
            .ToList();

        return new TeamStatisticsDto(
            team.Id,
            team.Name,
            BuildRecord(team.Id, completedMatches),
            completedMatches.Take(FormLength).Select(m => m.GetOutcomeFor(team.Id)!.Value).ToList(),
            squadStrength,
            players,
            BuildAwardLeaders(team, facts),
            now
        );
    }

    private static TeamRecordDto BuildRecord(Guid teamId, IReadOnlyList<Match> matches)
    {
        var outcomes = matches.Select(m => m.GetOutcomeFor(teamId)!.Value).ToList();
        var wins = outcomes.Count(o => o == MatchOutcome.Win);
        var draws = outcomes.Count(o => o == MatchOutcome.Draw);
        var losses = outcomes.Count(o => o == MatchOutcome.Loss);
        var goalsFor = matches.Sum(m => m.GetGoalsFor(teamId) ?? 0);
        var goalsAgainst = matches.Sum(m => m.GetGoalsAgainst(teamId) ?? 0);

        return new TeamRecordDto(
            matches.Count,
            wins,
            draws,
            losses,
            goalsFor,
            goalsAgainst,
            goalsFor - goalsAgainst,
            matches.Count(m => m.GetGoalsAgainst(teamId) == 0),
            wins * PointsForWin + draws * PointsForDraw,
            matches.Count == 0 ? 0 : Math.Round(100m * wins / matches.Count, 1)
        );
    }

    private static PlayerStatisticsDto BuildPlayerStatistics(
        TeamMember member,
        decimal overallRating,
        IReadOnlyList<Match> matches,
        MatchReviewFacts facts
    )
    {
        var sheets = matches
            .Select(m => m.Participants.FirstOrDefault(p => p.TeamMemberId == member.Id))
            .OfType<MatchParticipant>()
            .ToList();

        var awards = facts.AwardWins.Where(a => a.MemberId == member.Id).ToList();
        var ratings = facts.PerformanceRatings.Where(r => r.MemberId == member.Id).ToList();

        return new PlayerStatisticsDto(
            member.Id,
            member.DisplayName,
            member.ShirtNumber,
            member.PrimaryPosition,
            overallRating,
            sheets.Count,
            sheets.Count(p => p.IsStarter),
            awards.Count,
            awards.Count(a => a.AwardType == MatchAwardType.ManOfTheMatch),
            ratings.Count == 0 ? null : Math.Round(ratings.Average(r => r.AverageScore), 2),
            ratings.Select(r => r.MatchId).Distinct().Count()
        );
    }

    private List<AwardLeaderDto> BuildAwardLeaders(Team team, MatchReviewFacts facts)
    {
        return facts.AwardWins
            .GroupBy(a => (a.AwardType, a.CustomTitle))
            .Select(award =>
            {
                var leader = award
                    .GroupBy(a => a.MemberId)
                    .OrderByDescending(g => g.Count())
                    .First();

                var title = award.Key.CustomTitle ?? _enumLocalizer.Localize(award.Key.AwardType);
                var leaderName = team.Members.FirstOrDefault(m => m.Id == leader.Key)?.DisplayName
                                 ?? _enumLocalizer.Localize(PollMapper.FormerPlayerKey);

                return new AwardLeaderDto(award.Key.AwardType, title, leader.Key, leaderName, leader.Count());
            })
            .OrderBy(a => a.AwardType)
            .ThenBy(a => a.Title, StringComparer.CurrentCulture)
            .ToList();
    }
}
