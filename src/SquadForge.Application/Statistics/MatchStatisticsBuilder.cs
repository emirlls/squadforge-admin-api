using System;
using System.Collections.Generic;
using System.Linq;
using SquadForge.Dtos.Statistics;
using SquadForge.Entities.Matches;
using SquadForge.Entities.Polls;
using SquadForge.Entities.Teams;
using SquadForge.Enums;
using SquadForge.Localization;
using SquadForge.Profiles.Matches;
using SquadForge.Profiles.Polls;
using SquadForge.Profiles.Teams;
using SquadForge.Ratings;
using Volo.Abp.DependencyInjection;

namespace SquadForge.Statistics;

/// <summary>Side-by-side statistics of both teams of a match, built from team sheets and post-match polls.</summary>
public class MatchStatisticsBuilder : ITransientDependency
{
    private readonly IPlayerRatingCalculator _ratingCalculator;
    private readonly SquadForgeEnumLocalizer _enumLocalizer;
    private readonly TeamMapper _teamMapper;
    private readonly MatchMapper _matchMapper;

    public MatchStatisticsBuilder(
        IPlayerRatingCalculator ratingCalculator,
        SquadForgeEnumLocalizer enumLocalizer,
        TeamMapper teamMapper,
        MatchMapper matchMapper
    )
    {
        _ratingCalculator = ratingCalculator;
        _enumLocalizer = enumLocalizer;
        _teamMapper = teamMapper;
        _matchMapper = matchMapper;
    }

    public MatchStatisticsDto Build(
        Match match,
        Team homeTeam,
        Team? awayTeam,
        IReadOnlyList<Poll> closedMatchReviews,
        IReadOnlyList<Match> headToHeadMatches
    )
    {
        var facts = MatchReviewFacts.From(closedMatchReviews);

        return new MatchStatisticsDto(
            match.Id,
            match.Status,
            match.HomeScore,
            match.AwayScore,
            BuildSide(match, homeTeam, facts),
            awayTeam is null ? null : BuildSide(match, awayTeam, facts),
            awayTeam is null ? null : BuildHeadToHead(homeTeam.Id, headToHeadMatches)
        );
    }

    private TeamMatchStatisticsDto BuildSide(Match match, Team team, MatchReviewFacts facts)
    {
        var awards = facts.AwardOutcomes
            .Where(a => a.TeamId == team.Id && a.MatchId == match.Id)
            .Select(a => new MatchAwardResultDto(
                a.PollId,
                a.QuestionId,
                a.AwardType,
                a.Title ?? _enumLocalizer.Localize(a.AwardType),
                a.TotalVotes,
                a.Winners.Select(w => new AwardWinnerDto(w.MemberId, GetMemberName(match, team, w.MemberId), w.VoteCount)).ToList()))
            .ToList();

        var playerRatings = facts.PerformanceRatings
            .Where(r => r.TeamId == team.Id && r.MatchId == match.Id)
            .GroupBy(r => r.MemberId)
            .Select(g => new PlayerMatchRatingDto(
                g.Key,
                GetMemberName(match, team, g.Key),
                WeightedAverage(g.ToList()),
                g.Sum(r => r.VoteCount)))
            .OrderByDescending(r => r.AverageScore)
            .ToList();

        return new TeamMatchStatisticsDto(
            _teamMapper.ToMatchTeamDto(team),
            match.GetOutcomeFor(team.Id),
            CalculateTeamStrength(match, team),
            _matchMapper.ToTeamSheet(match, team.Id),
            awards,
            playerRatings,
            playerRatings.Count == 0 ? null : Math.Round(playerRatings.Average(r => r.AverageScore), 2)
        );
    }

    /// <summary>Average rating of the starters at the positions they were sheeted in.</summary>
    private decimal? CalculateTeamStrength(Match match, Team team)
    {
        var ratings = match.GetParticipants(team.Id)
            .Where(p => p.IsStarter && p.Position.HasValue && team.HasMember(p.TeamMemberId))
            .Select(p => _ratingCalculator.CalculateForPosition(team.GetMember(p.TeamMemberId).GetSkillProfile(), p.Position!.Value))
            .ToList();

        return ratings.Count == 0 ? null : Math.Round(ratings.Average(), 2);
    }

    private static HeadToHeadDto BuildHeadToHead(Guid homeTeamId, IReadOnlyList<Match> meetings)
    {
        var outcomes = meetings.Select(m => m.GetOutcomeFor(homeTeamId)!.Value).ToList();
        return new HeadToHeadDto(
            meetings.Count,
            outcomes.Count(o => o == MatchOutcome.Win),
            outcomes.Count(o => o == MatchOutcome.Loss),
            outcomes.Count(o => o == MatchOutcome.Draw)
        );
    }

    private string GetMemberName(Match match, Team team, Guid memberId)
    {
        return match.Participants.FirstOrDefault(p => p.TeamMemberId == memberId)?.DisplayName
               ?? team.Members.FirstOrDefault(m => m.Id == memberId)?.DisplayName
               ?? _enumLocalizer.Localize(PollMapper.FormerPlayerKey);
    }

    private static decimal WeightedAverage(IReadOnlyCollection<MatchReviewFacts.PerformanceRating> ratings)
    {
        var votes = ratings.Sum(r => r.VoteCount);
        return votes == 0 ? 0 : Math.Round(ratings.Sum(r => r.AverageScore * r.VoteCount) / votes, 2);
    }
}
